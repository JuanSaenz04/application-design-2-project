using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixAttractionVisitsRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Attractions_AttractionVisitedAttractionId",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "Occupancy",
                table: "Attractions");

            migrationBuilder.RenameColumn(
                name: "AttractionVisitedAttractionId",
                table: "Visits",
                newName: "AttractionId");

            migrationBuilder.RenameIndex(
                name: "IX_Visits_AttractionVisitedAttractionId",
                table: "Visits",
                newName: "IX_Visits_AttractionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Attractions_AttractionId",
                table: "Visits",
                column: "AttractionId",
                principalTable: "Attractions",
                principalColumn: "AttractionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Attractions_AttractionId",
                table: "Visits");

            migrationBuilder.RenameColumn(
                name: "AttractionId",
                table: "Visits",
                newName: "AttractionVisitedAttractionId");

            migrationBuilder.RenameIndex(
                name: "IX_Visits_AttractionId",
                table: "Visits",
                newName: "IX_Visits_AttractionVisitedAttractionId");

            migrationBuilder.AddColumn<int>(
                name: "Occupancy",
                table: "Attractions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Attractions_AttractionVisitedAttractionId",
                table: "Visits",
                column: "AttractionVisitedAttractionId",
                principalTable: "Attractions",
                principalColumn: "AttractionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
