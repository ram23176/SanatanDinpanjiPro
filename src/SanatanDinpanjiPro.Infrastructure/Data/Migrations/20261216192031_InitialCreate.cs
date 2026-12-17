using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanatanDinpanjiPro.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GeoNameId = table.Column<long>(type: "INTEGER", nullable: true),
                    CountryCode = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    CountryEn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CountryBn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StateEn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StateBn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DistrictEn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DistrictBn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    NameBn = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    ElevationM = table.Column<double>(type: "REAL", nullable: false),
                    TimeZoneId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    IsBuiltIn = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.CheckConstraint("CK_Locations_Elevation", "\"ElevationM\" BETWEEN -500 AND 9000");
                    table.CheckConstraint("CK_Locations_Latitude", "\"Latitude\" BETWEEN -90 AND 90");
                    table.CheckConstraint("CK_Locations_Longitude", "\"Longitude\" BETWEEN -180 AND 180");
                    table.CheckConstraint("CK_Locations_TimeZone", "length(\"TimeZoneId\") > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CountryCode_StateEn_NameEn",
                table: "Locations",
                columns: new[] { "CountryCode", "StateEn", "NameEn" });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_GeoNameId",
                table: "Locations",
                column: "GeoNameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "Locations");
        }
    }
}
