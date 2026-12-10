using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KaohsiungFireMvc.Migrations;

/// <inheritdoc />
public partial class _20261210183609_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DispatchCases",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                City = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CaseId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DispatchTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Units = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DispatchCases", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DispatchCases_City_CaseId",
            table: "DispatchCases",
            columns: new[] { "City", "CaseId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DispatchCases");
    }
}
