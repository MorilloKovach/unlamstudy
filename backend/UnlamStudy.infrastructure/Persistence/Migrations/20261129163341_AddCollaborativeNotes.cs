using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UnlamStudy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCollaborativeNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Url",
                table: "Resources",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "Resources",
                type: "character varying(30000)",
                maxLength: 30000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastEditorId",
                table: "Resources",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Resources",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "Resources",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "NoteEditProposals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ResourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedTitle = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ProposedContent = table.Column<string>(type: "character varying(30000)", maxLength: 30000, nullable: false),
                    ChangeSummary = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BaseVersion = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReviewedById = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoteEditProposals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoteEditProposals_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NoteEditProposals_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NoteEditProposals_Users_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Resources_LastEditorId",
                table: "Resources",
                column: "LastEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_NoteEditProposals_AuthorId",
                table: "NoteEditProposals",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_NoteEditProposals_ResourceId",
                table: "NoteEditProposals",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_NoteEditProposals_ResourceId_AuthorId_Pending",
                table: "NoteEditProposals",
                columns: new[] { "ResourceId", "AuthorId" },
                unique: true,
                filter: "\"Status\" = 'Pending'");

            migrationBuilder.CreateIndex(
                name: "IX_NoteEditProposals_ReviewedById",
                table: "NoteEditProposals",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_NoteEditProposals_Status",
                table: "NoteEditProposals",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_Resources_Users_LastEditorId",
                table: "Resources",
                column: "LastEditorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Resources_Users_LastEditorId",
                table: "Resources");

            migrationBuilder.DropTable(
                name: "NoteEditProposals");

            migrationBuilder.DropIndex(
                name: "IX_Resources_LastEditorId",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "LastEditorId",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Resources");

            migrationBuilder.AlterColumn<string>(
                name: "Url",
                table: "Resources",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);
        }
    }
}
