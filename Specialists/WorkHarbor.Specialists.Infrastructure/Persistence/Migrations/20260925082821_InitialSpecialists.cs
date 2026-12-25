using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSpecialists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "specialists");

            migrationBuilder.CreateTable(
                name: "specialist_profiles",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: false),
                    time_zone_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    is_hidden = table.Column<bool>(type: "boolean", nullable: false),
                    bio = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialist_profiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trades",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trades", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "availability_windows",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    day_of_week = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_availability_windows", x => x.id);
                    table.ForeignKey(
                        name: "fk_availability_windows_specialist_profiles_specialist_profile",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "specialist_payment_methods",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    method = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialist_payment_methods", x => x.id);
                    table.ForeignKey(
                        name: "fk_specialist_payment_methods_specialist_profiles_specialist_p",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "specialist_photos",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialist_photos", x => x.id);
                    table.ForeignKey(
                        name: "fk_specialist_photos_specialist_profiles_specialist_profile_id",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "catalog_services",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trade_id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalog_services", x => x.id);
                    table.ForeignKey(
                        name: "fk_catalog_services_trades_trade_id",
                        column: x => x.trade_id,
                        principalSchema: "specialists",
                        principalTable: "trades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "specialist_trades",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trade_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialist_trades", x => x.id);
                    table.ForeignKey(
                        name: "fk_specialist_trades_specialist_profiles_specialist_profile_id",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_specialist_trades_trades_trade_id",
                        column: x => x.trade_id,
                        principalSchema: "specialists",
                        principalTable: "trades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "specialist_services",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    catalog_service_id = table.Column<Guid>(type: "uuid", nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specialist_services", x => x.id);
                    table.ForeignKey(
                        name: "fk_specialist_services_catalog_services_catalog_service_id",
                        column: x => x.catalog_service_id,
                        principalSchema: "specialists",
                        principalTable: "catalog_services",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_specialist_services_specialist_profiles_specialist_profile_",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_availability_windows_specialist_profile_id_day_of_week",
                schema: "specialists",
                table: "availability_windows",
                columns: new[] { "specialist_profile_id", "day_of_week" });

            migrationBuilder.CreateIndex(
                name: "ix_catalog_services_trade_id",
                schema: "specialists",
                table: "catalog_services",
                column: "trade_id");

            migrationBuilder.CreateIndex(
                name: "ux_catalog_services_key",
                schema: "specialists",
                table: "catalog_services",
                column: "key",
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_specialist_payment_methods_specialist_profile_id_method",
                schema: "specialists",
                table: "specialist_payment_methods",
                columns: new[] { "specialist_profile_id", "method" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_specialist_photos_specialist_profile_id_file_id",
                schema: "specialists",
                table: "specialist_photos",
                columns: new[] { "specialist_profile_id", "file_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_specialist_profiles_user_id",
                schema: "specialists",
                table: "specialist_profiles",
                column: "user_id",
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_specialist_services_catalog_service_id",
                schema: "specialists",
                table: "specialist_services",
                column: "catalog_service_id");

            migrationBuilder.CreateIndex(
                name: "ux_specialist_services_specialist_profile_id_catalog_service_id",
                schema: "specialists",
                table: "specialist_services",
                columns: new[] { "specialist_profile_id", "catalog_service_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_specialist_trades_trade_id",
                schema: "specialists",
                table: "specialist_trades",
                column: "trade_id");

            migrationBuilder.CreateIndex(
                name: "ux_specialist_trades_specialist_profile_id_trade_id",
                schema: "specialists",
                table: "specialist_trades",
                columns: new[] { "specialist_profile_id", "trade_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_trades_key",
                schema: "specialists",
                table: "trades",
                column: "key",
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "availability_windows",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "specialist_payment_methods",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "specialist_photos",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "specialist_services",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "specialist_trades",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "catalog_services",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "specialist_profiles",
                schema: "specialists");

            migrationBuilder.DropTable(
                name: "trades",
                schema: "specialists");
        }
    }
}
