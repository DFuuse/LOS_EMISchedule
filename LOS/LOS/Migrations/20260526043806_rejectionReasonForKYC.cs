using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LOS.Migrations
{
    /// <inheritdoc />
    public partial class rejectionReasonForKYC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AadhaarRejectionReason",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PanRejectionReason",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalarySlipRejectionReason",
                table: "KYCDocuments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AadhaarRejectionReason",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "PanRejectionReason",
                table: "KYCDocuments");

            migrationBuilder.DropColumn(
                name: "SalarySlipRejectionReason",
                table: "KYCDocuments");
        }
    }
}
