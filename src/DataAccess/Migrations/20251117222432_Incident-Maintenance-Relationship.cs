using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IncidentMaintenanceRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Attractions_AttractionId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Maintenances_Incidents_IncidentId",
                table: "Maintenances");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Attractions_AttractionId",
                table: "Incidents",
                column: "AttractionId",
                principalTable: "Attractions",
                principalColumn: "AttractionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Maintenances_Incidents_IncidentId",
                table: "Maintenances",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "IncidentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Attractions_AttractionId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Maintenances_Incidents_IncidentId",
                table: "Maintenances");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Attractions_AttractionId",
                table: "Incidents",
                column: "AttractionId",
                principalTable: "Attractions",
                principalColumn: "AttractionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Maintenances_Incidents_IncidentId",
                table: "Maintenances",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "IncidentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
