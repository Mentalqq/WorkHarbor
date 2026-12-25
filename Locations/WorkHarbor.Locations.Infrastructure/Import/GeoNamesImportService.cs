using System.IO.Compression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Infrastructure.Persistence;

namespace WorkHarbor.Locations.Infrastructure.Import;

// GeoNames data is CC BY 4.0, which requires visible credit: see App/components/CityCredit.tsx.
public sealed partial class GeoNamesImportService
{
    private const string BaseUrl = "https://download.geonames.org/export/dump/";
    private const string Admin1FileName = "admin1CodesASCII.txt";
    private const int BatchSize = 2000;

    private readonly HttpClient _httpClient;
    private readonly LocationsModuleDbContext _db;
    private readonly GeoNamesImportOptions _options;
    private readonly ILogger<GeoNamesImportService> _logger;

    public GeoNamesImportService(
        HttpClient httpClient,
        LocationsModuleDbContext db,
        IOptions<GeoNamesImportOptions> options,
        ILogger<GeoNamesImportService> logger)
    {
        _httpClient = httpClient;
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public async Task ImportAsync(CancellationToken cancellationToken)
    {
        // AddRange of new rows is explicit; automatic change detection buys nothing here and is slow at this volume.
        _db.ChangeTracker.AutoDetectChangesEnabled = false;
        try
        {
            // All or nothing: GeoNamesSeedHostedService skips once any country exists.
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            var countries = await ImportCountriesAsync(cancellationToken);
            var regions = await ImportRegionsAsync(countries, cancellationToken);

            foreach (var source in GeoNamesCountries.All)
            {
                var imported = await ImportCitiesAsync(source, regions, cancellationToken);
                LogImported(_logger, imported, source.Name);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            _db.ChangeTracker.AutoDetectChangesEnabled = true;
        }
    }

    private async Task<Dictionary<string, CountryEntity>> ImportCountriesAsync(CancellationToken cancellationToken)
    {
        var countries = GeoNamesCountries.All.ToDictionary(
            source => source.IsoCode,
            source => CountryEntity.Create(
                source.IsoCode, source.Name, source.DialCode, source.CurrencyCode, source.Latitude, source.Longitude, source.DefaultZoom, isEnabled: true));

        _db.Countries.AddRange(countries.Values);
        await _db.SaveChangesAsync(cancellationToken);
        _db.ChangeTracker.Clear();

        return countries;
    }

    private async Task<Dictionary<(string CountryCode, string Admin1Code), RegionEntity>> ImportRegionsAsync(
        IReadOnlyDictionary<string, CountryEntity> countries, CancellationToken cancellationToken)
    {
        var countryCodes = countries.Keys.ToHashSet();
        var regions = new Dictionary<(string, string), RegionEntity>();

        await using var admin1Stream = await _httpClient.GetStreamAsync(BaseUrl + Admin1FileName, cancellationToken);
        using var reader = new StreamReader(admin1Stream);

        string? line;
        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            var parsed = GeoNamesAdmin1Parser.Parse(line, countryCodes);
            if (parsed is null)
                continue;

            regions[(parsed.CountryCode, parsed.Admin1Code)] =
                RegionEntity.Create(countries[parsed.CountryCode].Id, parsed.AsciiName);
        }

        _db.Regions.AddRange(regions.Values);
        await _db.SaveChangesAsync(cancellationToken);
        _db.ChangeTracker.Clear();

        return regions;
    }

    private async Task<int> ImportCitiesAsync(
        GeoNamesCountrySource source,
        Dictionary<(string CountryCode, string Admin1Code), RegionEntity> regions,
        CancellationToken cancellationToken)
    {
        using var archive = await DownloadZipAsync(source.DumpFileName, cancellationToken);
        var entry = archive.Entries.Single(e => e.Name == $"{source.IsoCode}.txt");

        await using var entryStream = entry.Open();
        using var reader = new StreamReader(entryStream);

        var batch = new List<CityEntity>(BatchSize);
        var total = 0;
        var skippedNoRegion = 0;
        var droppedBelowThreshold = 0;

        string? line;
        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            var parsed = GeoNamesRowParser.ParsePopulatedPlace(line);
            if (parsed is null || parsed.CountryCode != source.IsoCode)
                continue;

            if (!GeoNamesCityFilter.Keeps(parsed, _options.MinPopulation))
            {
                droppedBelowThreshold++;
                continue;
            }

            if (!regions.TryGetValue((parsed.CountryCode, parsed.Admin1Code), out var region))
            {
                skippedNoRegion++;
                continue;
            }

            batch.Add(CityEntity.Create(region.Id, parsed.AsciiName, parsed.TimeZone, parsed.Latitude, parsed.Longitude));
            total++;

            if (batch.Count == BatchSize)
                await FlushAsync(batch, cancellationToken);
        }

        if (batch.Count > 0)
            await FlushAsync(batch, cancellationToken);

        LogKept(_logger, source.Name, total, droppedBelowThreshold, _options.MinPopulation);

        if (skippedNoRegion > 0)
            LogSkippedWithoutRegion(_logger, skippedNoRegion, source.Name);

        return total;
    }

    // The response stream is forward-only; ZipArchive needs to seek to read the central directory.
    private async Task<ZipArchive> DownloadZipAsync(string fileName, CancellationToken cancellationToken)
    {
        await using var responseStream = await _httpClient.GetStreamAsync(BaseUrl + fileName, cancellationToken);
        var buffer = new MemoryStream();
        await responseStream.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;

        return new ZipArchive(buffer, ZipArchiveMode.Read);
    }

    private async Task FlushAsync(List<CityEntity> batch, CancellationToken cancellationToken)
    {
        _db.Cities.AddRange(batch);
        await _db.SaveChangesAsync(cancellationToken);
        _db.ChangeTracker.Clear();
        batch.Clear();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Imported {Count} cities for {Country}")]
    private static partial void LogImported(ILogger logger, int count, string country);

    [LoggerMessage(Level = LogLevel.Information, Message = "{Country}: kept {Kept} cities, dropped {Dropped} below population {MinPopulation}")]
    private static partial void LogKept(ILogger logger, string country, int kept, int dropped, long minPopulation);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Skipped {Count} {Country} rows with no matching region")]
    private static partial void LogSkippedWithoutRegion(ILogger logger, int count, string country);
}
