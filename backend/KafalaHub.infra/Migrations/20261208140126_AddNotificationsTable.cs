using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KafalaHub.infra.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Notifications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SponsorshipId",
                table: "Notifications",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SponsorshipId",
                table: "Notifications",
                column: "SponsorshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Sponsorships_SponsorshipId",
                table: "Notifications",
                column: "SponsorshipId",
                principalTable: "Sponsorships",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Sponsorships_SponsorshipId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_SponsorshipId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "SponsorshipId",
                table: "Notifications");
        }
    }
}
