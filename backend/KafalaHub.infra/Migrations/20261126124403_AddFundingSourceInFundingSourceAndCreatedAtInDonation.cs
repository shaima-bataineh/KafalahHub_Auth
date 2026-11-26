using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KafalaHub.infra.Migrations
{
    /// <inheritdoc />
    public partial class AddFundingSourceInFundingSourceAndCreatedAtInDonation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Donations",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Disbursements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DecisionAt",
                table: "Disbursements",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FundingSource",
                table: "Disbursements",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Donations_Status_CreatedAt",
                table: "Donations",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Disbursements_Status_FundingSource",
                table: "Disbursements",
                columns: new[] { "Status", "FundingSource" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Donations_Status_CreatedAt",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_Disbursements_Status_FundingSource",
                table: "Disbursements");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Disbursements");

            migrationBuilder.DropColumn(
                name: "DecisionAt",
                table: "Disbursements");

            migrationBuilder.DropColumn(
                name: "FundingSource",
                table: "Disbursements");
        }
    }
}
