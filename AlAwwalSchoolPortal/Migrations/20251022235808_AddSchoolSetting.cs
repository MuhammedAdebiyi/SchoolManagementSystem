using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlAwwalSchoolPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentSession",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "CurrentTerm",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "CurrentYear",
                table: "SchoolSettings");

            migrationBuilder.RenameColumn(
                name: "UpdatedOn",
                table: "SchoolSettings",
                newName: "Term");

            migrationBuilder.AddColumn<string>(
                name: "AcademicYear",
                table: "SchoolSettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SchoolSettings",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Session",
                table: "SchoolSettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicYear",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "Session",
                table: "SchoolSettings");

            migrationBuilder.RenameColumn(
                name: "Term",
                table: "SchoolSettings",
                newName: "UpdatedOn");

            migrationBuilder.AddColumn<string>(
                name: "CurrentSession",
                table: "SchoolSettings",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrentTerm",
                table: "SchoolSettings",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrentYear",
                table: "SchoolSettings",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}
