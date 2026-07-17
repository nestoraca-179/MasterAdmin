using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterAdmin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAuditLogProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "user_email",
                table: "AuditLogs",
                newName: "username");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "username",
                table: "AuditLogs",
                newName: "user_email");
        }
    }
}
