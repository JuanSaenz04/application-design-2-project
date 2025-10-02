using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SpecialEventTicketIncludedAttractionsRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttractionSpecialEventTicket");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_EventId",
                table: "Tickets",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Events_EventId",
                table: "Tickets",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Events_EventId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_EventId",
                table: "Tickets");

            migrationBuilder.CreateTable(
                name: "AttractionSpecialEventTicket",
                columns: table => new
                {
                    IncludedAttractionsAttractionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpecialEventTicketTicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttractionSpecialEventTicket", x => new { x.IncludedAttractionsAttractionId, x.SpecialEventTicketTicketId });
                    table.ForeignKey(
                        name: "FK_AttractionSpecialEventTicket_Attractions_IncludedAttractionsAttractionId",
                        column: x => x.IncludedAttractionsAttractionId,
                        principalTable: "Attractions",
                        principalColumn: "AttractionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttractionSpecialEventTicket_Tickets_SpecialEventTicketTicketId",
                        column: x => x.SpecialEventTicketTicketId,
                        principalTable: "Tickets",
                        principalColumn: "TicketId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttractionSpecialEventTicket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket",
                column: "SpecialEventTicketTicketId");
        }
    }
}
