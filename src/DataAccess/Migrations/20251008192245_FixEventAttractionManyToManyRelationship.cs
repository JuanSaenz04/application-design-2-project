using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixEventAttractionManyToManyRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attractions_Events_EventId",
                table: "Attractions");

            migrationBuilder.DropIndex(
                name: "IX_Attractions_EventId",
                table: "Attractions");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "Attractions");

            migrationBuilder.CreateTable(
                name: "EventAttraction",
                columns: table => new
                {
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AttractionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAttraction", x => new { x.EventId, x.AttractionId });
                    table.ForeignKey(
                        name: "FK_EventAttraction_Attractions_AttractionId",
                        column: x => x.AttractionId,
                        principalTable: "Attractions",
                        principalColumn: "AttractionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventAttraction_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventAttraction_AttractionId",
                table: "EventAttraction",
                column: "AttractionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventAttraction");

            migrationBuilder.AddColumn<Guid>(
                name: "EventId",
                table: "Attractions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_EventId",
                table: "Attractions",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attractions_Events_EventId",
                table: "Attractions",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId");
        }
    }
}
