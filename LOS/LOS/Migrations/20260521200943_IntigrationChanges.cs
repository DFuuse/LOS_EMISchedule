using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class IntigrationChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VerificationStatus",
                table: "KYCDocuments",
                newName: "SalarySlipVerificationStatus");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "KYCDocuments",
                newName: "PanVerificationStatus");

            migrationBuilder.RenameColumn(
                name: "DocumentType",
                table: "KYCDocuments",
                newName: "AadhaarVerificationStatus");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ScoreCards",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ScoreCards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedAt",
                table: "ScoreCards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ScoreCards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LoanDeals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifyAt",
                table: "LoanDeals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AadhaarFilePath",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AadhaarOriginalFileName",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AadhaarUploadedOn",
                table: "KYCDocuments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PanFilePath",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PanOriginalFileName",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PanUploadedOn",
                table: "KYCDocuments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalarySlipFilePath",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalarySlipOriginalFileName",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SalarySlipUploadedOn",
                table: "KYCDocuments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewStatus",
                table: "EligibilityResults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Customers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedAt",
                table: "Customers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "CibilReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "CibilReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedAt",
                table: "CibilReports",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "CibilReports",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ScoreCards");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ScoreCards");

            migrationBuilder.DropColumn(
                name: "ModifiedAt",
                table: "ScoreCards");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ScoreCards");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "ModifyAt",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "AadhaarFilePath",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "AadhaarOriginalFileName",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "AadhaarUploadedOn",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "PanFilePath",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "PanOriginalFileName",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "PanUploadedOn",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "SalarySlipFilePath",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "SalarySlipOriginalFileName",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "SalarySlipUploadedOn",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "ReviewStatus",
                table: "EligibilityResults");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "ModifiedAt",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "CibilReports");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CibilReports");

            migrationBuilder.DropColumn(
                name: "ModifiedAt",
                table: "CibilReports");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "CibilReports");

            migrationBuilder.RenameColumn(
                name: "SalarySlipVerificationStatus",
                table: "KYCDocuments",
                newName: "VerificationStatus");

            migrationBuilder.RenameColumn(
                name: "PanVerificationStatus",
                table: "KYCDocuments",
                newName: "FilePath");

            migrationBuilder.RenameColumn(
                name: "AadhaarVerificationStatus",
                table: "KYCDocuments",
                newName: "DocumentType");
        }
    }
}
