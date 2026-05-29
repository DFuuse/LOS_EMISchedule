using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class newChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PenaltyCharges");

            migrationBuilder.DropColumn(
                name: "FirstEMIDate",
                table: "LoanAccounts");

            migrationBuilder.DropColumn(
                name: "NextEMIDate",
                table: "LoanAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "InterestAccruals");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "ForeclosureRequests");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "ForeclosureRequests",
                newName: "CreatedDate");

            migrationBuilder.AddColumn<string>(
                name: "BankAccountNo",
                table: "LoanDeals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "LoanDeals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IFSCCode",
                table: "LoanDeals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PrefferedDate",
                table: "LoanDeals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RemainingTenureMonths",
                table: "LoanAccounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TicketStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CustomerId",
                table: "Tickets",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropColumn(
                name: "BankAccountNo",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "IFSCCode",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "PrefferedDate",
                table: "LoanDeals");

            migrationBuilder.DropColumn(
                name: "RemainingTenureMonths",
                table: "LoanAccounts");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "ForeclosureRequests",
                newName: "RequestDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PenaltyCharges",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstEMIDate",
                table: "LoanAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "NextEMIDate",
                table: "LoanAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "InterestAccruals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "ForeclosureRequests",
                type: "datetime2",
                nullable: true);
        }
    }
}
