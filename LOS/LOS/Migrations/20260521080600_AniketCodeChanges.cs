using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class AniketCodeChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SanctionLetters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SanctionLetters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ReviewStatus",
                table: "DealReviews",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewDate",
                table: "DealReviews",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews",
                column: "OfficerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SanctionLetters");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SanctionLetters");

            migrationBuilder.DropColumn(
                name: "ReviewDate",
                table: "DealReviews");

            migrationBuilder.AlterColumn<string>(
                name: "ReviewStatus",
                table: "DealReviews",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_DealReviews_Customers_OfficerId",
                table: "DealReviews",
                column: "OfficerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
