using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class LoginAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews");

            migrationBuilder.DropIndex(
                name: "IX_ScoreCards_CustomerId",
                table: "ScoreCards");

            migrationBuilder.DropIndex(
                name: "IX_EligibilityResults_CustomerId",
                table: "EligibilityResults");

            migrationBuilder.DropIndex(
                name: "IX_CibilReports_CustomerId",
                table: "CibilReports");

            migrationBuilder.DropColumn(
                name: "ApprovedAmount",
                table: "LoanDeals");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Customers",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "Customers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Customers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ScoreCards_CustomerId",
                table: "ScoreCards",
                column: "CustomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityResults_CustomerId",
                table: "EligibilityResults",
                column: "CustomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CibilReports_CustomerId",
                table: "CibilReports",
                column: "CustomerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews",
                column: "OfficerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews");

            migrationBuilder.DropIndex(
                name: "IX_ScoreCards_CustomerId",
                table: "ScoreCards");

            migrationBuilder.DropIndex(
                name: "IX_EligibilityResults_CustomerId",
                table: "EligibilityResults");

            migrationBuilder.DropIndex(
                name: "IX_CibilReports_CustomerId",
                table: "CibilReports");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Customers");

            migrationBuilder.AddColumn<decimal>(
                name: "ApprovedAmount",
                table: "LoanDeals",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScoreCards_CustomerId",
                table: "ScoreCards",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityResults_CustomerId",
                table: "EligibilityResults",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CibilReports_CustomerId",
                table: "CibilReports",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews",
                column: "OfficerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
