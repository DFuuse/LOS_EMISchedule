using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class fieldsChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterestAccruals_EMISchedules_EMIScheduleId",
                table: "InterestAccruals");

            migrationBuilder.DropIndex(
                name: "IX_InterestAccruals_EMIScheduleId",
                table: "InterestAccruals");

            migrationBuilder.DropIndex(
                name: "IX_InterestAccruals_LoanAccountId",
                table: "InterestAccruals");

            migrationBuilder.DropColumn(
                name: "AccrualDate",
                table: "InterestAccruals");

            migrationBuilder.DropColumn(
                name: "EMIScheduleId",
                table: "InterestAccruals");

            migrationBuilder.DropColumn(
                name: "CustomerNote",
                table: "ForeclosureRequests");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMode",
                table: "LoanPayments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "PaymentType",
                table: "LoanPayments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PenaltyAmount",
                table: "LoanPayments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "LoanStatus",
                table: "LoanAccounts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<int>(
                name: "GeneratedInstallments",
                table: "LoanAccounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextEMIDate",
                table: "LoanAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_InterestAccruals_LoanAccountId",
                table: "InterestAccruals",
                column: "LoanAccountId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InterestAccruals_LoanAccountId",
                table: "InterestAccruals");

            migrationBuilder.DropColumn(
                name: "PaymentType",
                table: "LoanPayments");

            migrationBuilder.DropColumn(
                name: "PenaltyAmount",
                table: "LoanPayments");

            migrationBuilder.DropColumn(
                name: "GeneratedInstallments",
                table: "LoanAccounts");

            migrationBuilder.DropColumn(
                name: "NextEMIDate",
                table: "LoanAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMode",
                table: "LoanPayments",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LoanStatus",
                table: "LoanAccounts",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "AccrualDate",
                table: "InterestAccruals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "EMIScheduleId",
                table: "InterestAccruals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CustomerNote",
                table: "ForeclosureRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterestAccruals_EMIScheduleId",
                table: "InterestAccruals",
                column: "EMIScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_InterestAccruals_LoanAccountId",
                table: "InterestAccruals",
                column: "LoanAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterestAccruals_EMISchedules_EMIScheduleId",
                table: "InterestAccruals",
                column: "EMIScheduleId",
                principalTable: "EMISchedules",
                principalColumn: "EMIScheduleId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
