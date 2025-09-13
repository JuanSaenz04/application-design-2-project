using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UserRolesRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttractionSpecialEventTicket_SpecialEventTicket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialEventTicket_Users_OwnerId",
                table: "SpecialEventTicket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpecialEventTicket",
                table: "SpecialEventTicket");

            migrationBuilder.RenameTable(
                name: "SpecialEventTicket",
                newName: "Ticket");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialEventTicket_OwnerId",
                table: "Ticket",
                newName: "IX_Ticket_OwnerId");

            migrationBuilder.AddColumn<string>(
                name: "TicketType",
                table: "Ticket",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket",
                column: "TicketId");

            migrationBuilder.CreateTable(
                name: "Visits",
                columns: table => new
                {
                    VisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExitTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttractionVisitedAttractionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visits", x => x.VisitId);
                    table.ForeignKey(
                        name: "FK_Visits_Attractions_AttractionVisitedAttractionId",
                        column: x => x.AttractionVisitedAttractionId,
                        principalTable: "Attractions",
                        principalColumn: "AttractionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Visits_Ticket_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Ticket",
                        principalColumn: "TicketId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visits_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visits_AttractionVisitedAttractionId",
                table: "Visits",
                column: "AttractionVisitedAttractionId");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_TicketId",
                table: "Visits",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_UserId",
                table: "Visits",
                column: "UserId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttractionSpecialEventTicket_Ticket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Users_OwnerId",
                table: "Ticket");

            migrationBuilder.DropTable(
                name: "Visits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket");

            migrationBuilder.DropColumn(
                name: "TicketType",
                table: "Ticket");

            migrationBuilder.RenameTable(
                name: "Ticket",
                newName: "SpecialEventTicket");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_OwnerId",
                table: "SpecialEventTicket",
                newName: "IX_SpecialEventTicket_OwnerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpecialEventTicket",
                table: "SpecialEventTicket",
                column: "TicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttractionSpecialEventTicket_SpecialEventTicket_SpecialEventTicketTicketId",
                table: "AttractionSpecialEventTicket",
                column: "SpecialEventTicketTicketId",
                principalTable: "SpecialEventTicket",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialEventTicket_Users_OwnerId",
                table: "SpecialEventTicket",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
