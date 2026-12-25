using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkHarbor.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpRedemption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "redeemed_at",
                schema: "identity",
                table: "otp_codes",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "redeemed_at",
                schema: "identity",
                table: "otp_codes");
        }
    }
}
