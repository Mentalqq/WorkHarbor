using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecialistSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "published_at",
                schema: "specialists",
                table: "specialist_profiles",
                type: "timestamp with time zone",
                nullable: true);

            // status 1 = Live; without a publish time they would sort last in "recommended".
            migrationBuilder.Sql("UPDATE specialists.specialist_profiles SET published_at = created_at WHERE status = 1;");

            migrationBuilder.CreateTable(
                name: "saved_specialists",
                schema: "specialists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    specialist_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_saved_specialists", x => x.id);
                    table.ForeignKey(
                        name: "fk_saved_specialists_specialist_profiles_specialist_profile_id",
                        column: x => x.specialist_profile_id,
                        principalSchema: "specialists",
                        principalTable: "specialist_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_specialist_profiles_city_id_status",
                schema: "specialists",
                table: "specialist_profiles",
                columns: new[] { "city_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_saved_specialists_specialist_profile_id",
                schema: "specialists",
                table: "saved_specialists",
                column: "specialist_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_saved_specialists_user_id_created_at",
                schema: "specialists",
                table: "saved_specialists",
                columns: new[] { "user_id", "created_at" },
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_saved_specialists_user_id_specialist_profile_id",
                schema: "specialists",
                table: "saved_specialists",
                columns: new[] { "user_id", "specialist_profile_id" },
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "saved_specialists",
                schema: "specialists");

            migrationBuilder.DropIndex(
                name: "ix_specialist_profiles_city_id_status",
                schema: "specialists",
                table: "specialist_profiles");

            migrationBuilder.DropColumn(
                name: "published_at",
                schema: "specialists",
                table: "specialist_profiles");
        }
    }
}
