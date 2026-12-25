param(
    [Parameter(Mandatory)][ValidateSet('regenerate', 'reset', 'apply', 'export')] $Action,
    [string[]] $Modules,
    [string] $Container = 'workharbor-postgres'
)

$ErrorActionPreference = 'Stop'

$EphemeralTables = @('__ef_migrations_history', 'otp_codes', 'refresh_sessions')

$Root = Split-Path -Parent $PSScriptRoot
$DataDir = Join-Path $PSScriptRoot 'Data'
$StartupProject = 'Host/WorkHarbor.Host'
$SettingsFile = Join-Path $Root "$StartupProject/appsettings.Development.json"
$RestrictKey = 'workharbor'

function ConvertFrom-ConnectionString([string] $Text) {
    $map = @{}
    foreach ($pair in $Text -split ';') {
        if ($pair.Trim()) {
            $key, $value = $pair -split '=', 2
            $map[$key.Trim()] = $value.Trim()
        }
    }
    $map
}

function Get-AllModules {
    $settings = Get-Content -LiteralPath $SettingsFile -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($dir in Get-ChildItem -LiteralPath $Root -Directory | Sort-Object Name) {
        $name = $dir.Name
        $project = "$name/WorkHarbor.$name.Infrastructure"
        $context = Join-Path $Root "$project/Persistence/${name}ModuleDbContext.cs"
        if (-not (Test-Path -LiteralPath $context)) { continue }

        $text = $settings.ConnectionStrings.$name
        if (-not $text) { throw "No ConnectionStrings.$name in $SettingsFile." }
        $conn = ConvertFrom-ConnectionString $text
        if ($conn['Host'] -notin @('localhost', '127.0.0.1')) {
            throw "Module $name points at host '$($conn['Host'])'. This script only touches localhost databases."
        }
        if ($conn['Database'] -notmatch '^[a-z0-9_]+$') { throw "Unsupported database name '$($conn['Database'])' for $name." }

        [pscustomobject]@{
            Name       = $name
            Schema     = $name.ToLowerInvariant()
            Database   = $conn['Database']
            User       = $conn['Username']
            Password   = $conn['Password']
            Project    = $project
            Context    = "${name}ModuleDbContext"
            Migrations = Join-Path $Root "$project/Persistence/Migrations"
            DataFile   = Join-Path $DataDir "$($name.ToLowerInvariant()).sql"
        }
    }
}

function Select-Modules($All) {
    if (-not $Modules) { return @($All) }
    $wanted = @($Modules | ForEach-Object { $_ -split ',' } | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() })
    foreach ($w in $wanted) {
        if ($All.Name -notcontains $w) { throw "Unknown module '$w'. Available: $($All.Name -join ', ')." }
    }
    @($All | Where-Object { $wanted -contains $_.Name })
}

function Invoke-Native([string] $What, [string] $Exe, [string[]] $ExeArgs) {
    & $Exe @ExeArgs | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "$What failed ($Exe exit code $LASTEXITCODE)." }
}

function Invoke-InContainer($Module, [string] $What, [string[]] $Command) {
    Invoke-Native $What 'docker' (@('exec', '-e', "PGPASSWORD=$($Module.Password)", $Container) + $Command)
}

function Invoke-Psql($Module, [string] $Database, [string] $What, [string[]] $PsqlArgs) {
    Invoke-InContainer $Module $What (@('psql', '-U', $Module.User, '-d', $Database, '-v', 'ON_ERROR_STOP=1', '-q') + $PsqlArgs)
}

function Invoke-Ef($Module, [string[]] $EfArgs, [string] $What, [string[]] $HostArgs = @()) {
    Push-Location $Root
    try {
        Invoke-Native $What 'dotnet' (@('ef') + $EfArgs + @('--project', $Module.Project, '--startup-project', $StartupProject, '--context', $Module.Context) + $HostArgs)
    }
    finally { Pop-Location }
}

function Invoke-Regenerate($Module, [string] $BackupRoot) {
    $backup = Join-Path $BackupRoot $Module.Name
    New-Item -ItemType Directory -Path $backup -Force | Out-Null
    $old = @(Get-ChildItem -LiteralPath $Module.Migrations -Force -ErrorAction SilentlyContinue)
    foreach ($item in $old) { Move-Item -LiteralPath $item.FullName -Destination $backup }
    Write-Host "$($Module.Name): moved $($old.Count) old migration files to $backup"

    Invoke-Ef $Module @('migrations', 'add', "Initial$($Module.Name)", '--output-dir', 'Persistence/Migrations') "$($Module.Name) migrations add (old files are in $backup)"
    Write-Host "$($Module.Name): regenerated Initial$($Module.Name); backup at $backup"
}

function Remove-Database($Module) {
    Invoke-Psql $Module 'postgres' "$($Module.Name) drop database" @('-c', "DROP DATABASE IF EXISTS $($Module.Database) WITH (FORCE)")
}

function Update-Database($Module) {
    Invoke-Ef $Module @('database', 'update') "$($Module.Name) database update" @('--', '--environment', 'Development')
}

function Invoke-Apply($Module) {
    if (-not (Test-Path -LiteralPath $Module.DataFile)) {
        Write-Host "$($Module.Name): no data file, nothing to apply"
        return
    }
    $inside = "/tmp/workharbor-$($Module.Schema)-apply.sql"
    Invoke-Native "$($Module.Name) docker cp" 'docker' @('cp', $Module.DataFile, "${Container}:$inside")
    try {
        Invoke-Psql $Module $Module.Database "$($Module.Name) apply" @('--single-transaction', '-o', '/dev/null', '-f', $inside)
    }
    finally { & docker exec $Container rm -f $inside | Out-Null }
    Write-Host "$($Module.Name): applied $($Module.DataFile)"
}

function Invoke-Export($Module) {
    $inside = "/tmp/workharbor-$($Module.Schema)-export.sql"
    $dump = @('pg_dump', '-U', $Module.User, '-d', $Module.Database, '--data-only', '--column-inserts', '--on-conflict-do-nothing',
        '--no-owner', '--no-privileges', "--schema=$($Module.Schema)", "--restrict-key=$RestrictKey", '-f', $inside)
    foreach ($table in $EphemeralTables) { $dump += @('-T', "$($Module.Schema).$table") }

    try {
        Invoke-InContainer $Module "$($Module.Name) pg_dump" $dump

        & docker exec $Container grep -q '^INSERT INTO' $inside
        if ($LASTEXITCODE -gt 1) { throw "$($Module.Name) grep failed (docker exit code $LASTEXITCODE)." }
        $hasRows = $LASTEXITCODE -eq 0

        if ($hasRows) {
            New-Item -ItemType Directory -Path $DataDir -Force | Out-Null
            Invoke-Native "$($Module.Name) docker cp" 'docker' @('cp', "${Container}:$inside", $Module.DataFile)
            Write-Host "$($Module.Name): exported to $($Module.DataFile)"
        }
        else {
            Remove-Item -LiteralPath $Module.DataFile -ErrorAction SilentlyContinue
            Write-Host "$($Module.Name): no rows in exported tables, no data file"
        }
    }
    finally { & docker exec $Container rm -f $inside | Out-Null }
}

try {
    $selected = Select-Modules @(Get-AllModules)
    if (-not $selected) { throw "No modules found under $Root." }

    if ($Action -in 'regenerate', 'reset') {
        Push-Location $Root
        try { Invoke-Native 'dotnet tool restore' 'dotnet' @('tool', 'restore') }
        finally { Pop-Location }
    }

    switch ($Action) {
        'regenerate' {
            $backupRoot = Join-Path $env:TEMP "workharbor-old-migrations\$(Get-Date -Format 'yyyyMMdd-HHmmss')"
            foreach ($m in $selected) { Invoke-Regenerate $m $backupRoot }
            Write-Host "Old migrations backed up under $backupRoot"
        }
        'reset' {
            foreach ($m in $selected) {
                Remove-Database $m
                Update-Database $m
                Write-Host "$($m.Name): database $($m.Database) recreated and migrated"
            }
            foreach ($m in $selected) { Invoke-Apply $m }
        }
        'apply' { foreach ($m in $selected) { Invoke-Apply $m } }
        'export' { foreach ($m in $selected) { Invoke-Export $m } }
    }
}
catch {
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
