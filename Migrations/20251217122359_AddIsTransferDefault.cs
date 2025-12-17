using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MicrocareMVC.Migrations
{
    public partial class AddIsTransferDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_patients",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "ApprovalLimit",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "EligibilityPurpose",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "MRN",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "MembershipNo",
                table: "patients");

            migrationBuilder.RenameTable(
                name: "patients",
                newName: "Patients");

            migrationBuilder.AlterColumn<bool>(
                name: "Referral",
                table: "Patients",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patients",
                table: "Patients",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Patients",
                table: "Patients");

            migrationBuilder.RenameTable(
                name: "Patients",
                newName: "patients");

            migrationBuilder.AlterColumn<string>(
                name: "Referral",
                table: "patients",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<decimal>(
                name: "ApprovalLimit",
                table: "patients",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityPurpose",
                table: "patients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "patients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IssueDate",
                table: "patients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MRN",
                table: "patients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MembershipNo",
                table: "patients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_patients",
                table: "patients",
                column: "Id");
        }
    }
}
