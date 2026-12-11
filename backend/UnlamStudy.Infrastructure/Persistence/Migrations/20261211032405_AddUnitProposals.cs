using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UnlamStudy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitProposals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UnitProposals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangeSummary = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewedById = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitProposals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitProposals_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UnitProposals_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnitProposals_Users_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "UnitProposalItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitProposalId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExistingUnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    UnitNumber = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitProposalItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitProposalItems_UnitProposals_UnitProposalId",
                        column: x => x.UnitProposalId,
                        principalTable: "UnitProposals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UnitProposalItems_Units_ExistingUnitId",
                        column: x => x.ExistingUnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposalItems_ExistingUnitId",
                table: "UnitProposalItems",
                column: "ExistingUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposalItems_UnitProposalId_UnitNumber",
                table: "UnitProposalItems",
                columns: new[] { "UnitProposalId", "UnitNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposals_AuthorId",
                table: "UnitProposals",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposals_ReviewedById",
                table: "UnitProposals",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposals_Status",
                table: "UnitProposals",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposals_SubjectId",
                table: "UnitProposals",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitProposals_SubjectId_AuthorId_Pending",
                table: "UnitProposals",
                columns: new[] { "SubjectId", "AuthorId" },
                unique: true,
                filter: "\"Status\" = 'Pending'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UnitProposalItems");

            migrationBuilder.DropTable(
                name: "UnitProposals");
        }
    }
}
