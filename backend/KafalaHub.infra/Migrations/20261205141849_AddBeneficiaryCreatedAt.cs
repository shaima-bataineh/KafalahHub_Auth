using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KafalaHub.infra.Migrations
{
    /// <inheritdoc />
    public partial class AddBeneficiaryCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Beneficiaries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql("""
                  UPDATE "Beneficiaries"
                  SET "CreatedAt" = CURRENT_TIMESTAMP
                 WHERE "CreatedAt" IS NULL;
        """);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Beneficiaries",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Beneficiaries");
        }
    }
}
