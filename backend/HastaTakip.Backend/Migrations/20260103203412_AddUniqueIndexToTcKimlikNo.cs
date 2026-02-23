using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HastaTakip.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToTcKimlikNo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Patients");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Patients",
                newName: "TcKimlikNo");

            migrationBuilder.AddColumn<string>(
                name: "Diseases",
                table: "Patients",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoctorNotes",
                table: "Patients",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastVisitDate",
                table: "Patients",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextVisitDate",
                table: "Patients",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_TcKimlikNo",
                table: "Patients",
                column: "TcKimlikNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_TcKimlikNo",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Diseases",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DoctorNotes",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "LastVisitDate",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "NextVisitDate",
                table: "Patients");

            migrationBuilder.RenameColumn(
                name: "TcKimlikNo",
                table: "Patients",
                newName: "Gender");

            migrationBuilder.AddColumn<DateTime>(
                name: "BirthDate",
                table: "Patients",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
