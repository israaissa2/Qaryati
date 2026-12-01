using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qaryati.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "AuditEntries",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    At = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BeforeJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Governorates",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governorates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sources",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    ReferenceDetails = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PublishedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Villages",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NameOrigin = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    NameOriginSourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GovernorateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Municipality = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    LocationDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ElevationMeters = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    LandAreaKm2 = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Villages", x => x.Id);
                    table.CheckConstraint("CK_Villages_LandArea", "[LandAreaKm2] IS NULL OR [LandAreaKm2] >= 0");
                    table.CheckConstraint("CK_Villages_Latitude", "[Latitude] BETWEEN -90 AND 90");
                    table.CheckConstraint("CK_Villages_Longitude", "[Longitude] BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "FK_Villages_Governorates_GovernorateId",
                        column: x => x.GovernorateId,
                        principalSchema: "dbo",
                        principalTable: "Governorates",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Villages_Sources_NameOriginSourceId",
                        column: x => x.NameOriginSourceId,
                        principalSchema: "dbo",
                        principalTable: "Sources",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KnowledgeEntries",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EventYear = table.Column<int>(type: "int", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VillageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnowledgeEntries", x => x.Id);
                    table.CheckConstraint("CK_Knowledge_Coordinates", "([Latitude] IS NULL AND [Longitude] IS NULL)\n                OR\n                ([Latitude] IS NOT NULL\n                 AND [Longitude] IS NOT NULL\n                 AND [Latitude] BETWEEN -90 AND 90\n                 AND [Longitude] BETWEEN -180 AND 180)");
                    table.ForeignKey(
                        name: "FK_KnowledgeEntries_Sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "dbo",
                        principalTable: "Sources",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_KnowledgeEntries_Villages_VillageId",
                        column: x => x.VillageId,
                        principalSchema: "dbo",
                        principalTable: "Villages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NearbyPlaces",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    RelatedVillageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PlaceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Relationship = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DistanceKm = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: true),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VillageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NearbyPlaces", x => x.Id);
                    table.CheckConstraint("CK_NearbyPlaces_Distance", "[DistanceKm] IS NULL OR [DistanceKm] >= 0");
                    table.CheckConstraint("CK_NearbyPlaces_NotSelf", "[RelatedVillageId] IS NULL OR [RelatedVillageId] <> [VillageId]");
                    table.ForeignKey(
                        name: "FK_NearbyPlaces_Sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "dbo",
                        principalTable: "Sources",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NearbyPlaces_Villages_RelatedVillageId",
                        column: x => x.RelatedVillageId,
                        principalSchema: "dbo",
                        principalTable: "Villages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NearbyPlaces_Villages_VillageId",
                        column: x => x.VillageId,
                        principalSchema: "dbo",
                        principalTable: "Villages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PopulationRecords",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Population = table.Column<long>(type: "bigint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VillageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PopulationRecords", x => x.Id);
                    table.CheckConstraint("CK_Population_Value", "[Population] >= 0");
                    table.CheckConstraint("CK_Population_Year", "[Year] >= 1");
                    table.ForeignKey(
                        name: "FK_PopulationRecords_Sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "dbo",
                        principalTable: "Sources",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PopulationRecords_Villages_VillageId",
                        column: x => x.VillageId,
                        principalSchema: "dbo",
                        principalTable: "Villages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VillageNames",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VillageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VillageNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VillageNames_Sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "dbo",
                        principalTable: "Sources",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VillageNames_Villages_VillageId",
                        column: x => x.VillageId,
                        principalSchema: "dbo",
                        principalTable: "Villages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_EntityType_EntityId_At",
                schema: "dbo",
                table: "AuditEntries",
                columns: new[] { "EntityType", "EntityId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_Governorates_NameAr",
                schema: "dbo",
                table: "Governorates",
                column: "NameAr",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Governorates_NameEn",
                schema: "dbo",
                table: "Governorates",
                column: "NameEn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KnowledgeEntries_SourceId",
                schema: "dbo",
                table: "KnowledgeEntries",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_KnowledgeEntries_VillageId_Kind",
                schema: "dbo",
                table: "KnowledgeEntries",
                columns: new[] { "VillageId", "Kind" });

            migrationBuilder.CreateIndex(
                name: "IX_KnowledgeEntries_VillageId_Status",
                schema: "dbo",
                table: "KnowledgeEntries",
                columns: new[] { "VillageId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_NearbyPlaces_RelatedVillageId",
                schema: "dbo",
                table: "NearbyPlaces",
                column: "RelatedVillageId");

            migrationBuilder.CreateIndex(
                name: "IX_NearbyPlaces_SourceId",
                schema: "dbo",
                table: "NearbyPlaces",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_NearbyPlaces_VillageId_Status",
                schema: "dbo",
                table: "NearbyPlaces",
                columns: new[] { "VillageId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PopulationRecords_SourceId",
                schema: "dbo",
                table: "PopulationRecords",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_PopulationRecords_VillageId_Status",
                schema: "dbo",
                table: "PopulationRecords",
                columns: new[] { "VillageId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PopulationRecords_VillageId_Year_SourceId",
                schema: "dbo",
                table: "PopulationRecords",
                columns: new[] { "VillageId", "Year", "SourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VillageNames_Name",
                schema: "dbo",
                table: "VillageNames",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_VillageNames_SourceId",
                schema: "dbo",
                table: "VillageNames",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_VillageNames_VillageId_Status",
                schema: "dbo",
                table: "VillageNames",
                columns: new[] { "VillageId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Villages_GovernorateId_NameAr",
                schema: "dbo",
                table: "Villages",
                columns: new[] { "GovernorateId", "NameAr" });

            migrationBuilder.CreateIndex(
                name: "IX_Villages_NameAr",
                schema: "dbo",
                table: "Villages",
                column: "NameAr");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_NameEn",
                schema: "dbo",
                table: "Villages",
                column: "NameEn");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_NameOriginSourceId",
                schema: "dbo",
                table: "Villages",
                column: "NameOriginSourceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditEntries",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "KnowledgeEntries",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "NearbyPlaces",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PopulationRecords",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "VillageNames",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Villages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Governorates",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Sources",
                schema: "dbo");
        }
    }
}
