using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UFP.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthenticationAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_CreatedAtUtc",
                schema: "identity",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_IsActive",
                schema: "identity",
                table: "users");

            migrationBuilder.CreateTable(
                name: "authentication_audits",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Success = table.Column<bool>(type: "boolean", nullable: false),
                    FailureReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_authentication_audits", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_CreatedAtUtc",
                schema: "identity",
                table: "users",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_users_IsActive",
                schema: "identity",
                table: "users",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_authentication_audits_CreatedAtUtc",
                schema: "identity",
                table: "authentication_audits",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_authentication_audits_Email",
                schema: "identity",
                table: "authentication_audits",
                column: "Email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "authentication_audits",
                schema: "identity");

            migrationBuilder.DropIndex(
                name: "IX_users_CreatedAtUtc",
                schema: "identity",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_IsActive",
                schema: "identity",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_CreatedAtUtc",
                schema: "identity",
                table: "users",
                column: "CreatedAtUtc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_IsActive",
                schema: "identity",
                table: "users",
                column: "IsActive",
                unique: true);
        }
    }
}
