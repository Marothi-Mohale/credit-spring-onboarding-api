using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CreditSpring.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicantPersonalDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Applicants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Dependants",
                table: "Applicants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "Applicants",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Applicants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Province",
                table: "Applicants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ResidentialAddressLine1",
                table: "Applicants",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ResidentialAddressLine2",
                table: "Applicants",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "Dependants",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "Province",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ResidentialAddressLine1",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "ResidentialAddressLine2",
                table: "Applicants");
        }
    }
}
