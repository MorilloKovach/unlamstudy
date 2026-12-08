using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UnlamStudy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserSubjectApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "UserSubjects",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "UserSubjects",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "UserSubjects");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "UserSubjects");
        }
    }
}
