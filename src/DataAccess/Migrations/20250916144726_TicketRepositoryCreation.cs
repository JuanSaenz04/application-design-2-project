using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TicketRepositoryCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttractionSpecialEventTicket_Ticket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Users_OwnerId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Ticket_TicketId",
                table: "Visits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket");

            migrationBuilder.RenameTable(
                name: "Ticket",
                newName: "Tickets");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_OwnerId",
                table: "Tickets",
                newName: "IX_Tickets_OwnerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets",
                column: "TicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttractionSpecialEventTicket_Tickets_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket",
                column: "SpecialEventTicketTicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Users_OwnerId",
                table: "Tickets",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Tickets_TicketId",
                table: "Visits",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttractionSpecialEventTicket_Tickets_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Users_OwnerId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Tickets_TicketId",
                table: "Visits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets");

            migrationBuilder.RenameTable(
                name: "Tickets",
                newName: "Ticket");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_OwnerId",
                table: "Ticket",
                newName: "IX_Ticket_OwnerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket",
                column: "TicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttractionSpecialEventTicket_Ticket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket",
                column: "SpecialEventTicketTicketId",
                principalTable: "Ticket",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Users_OwnerId",
                table: "Ticket",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Ticket_TicketId",
                table: "Visits",
                column: "TicketId",
                principalTable: "Ticket",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
