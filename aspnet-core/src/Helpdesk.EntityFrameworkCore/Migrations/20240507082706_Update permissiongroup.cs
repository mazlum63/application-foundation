using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helpdesk.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class Updatepermissiongroup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_PermissionEntity",
            table: "PermissionEntity");

        migrationBuilder.RenameTable(
            name: "PermissionEntity",
            newName: "Permissions");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Permissions",
            table: "Permissions",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "PermissionGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PermissionGroups", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PermissionGroups");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Permissions",
            table: "Permissions");

        migrationBuilder.RenameTable(
            name: "Permissions",
            newName: "PermissionEntity");

        migrationBuilder.AddPrimaryKey(
            name: "PK_PermissionEntity",
            table: "PermissionEntity",
            column: "Id");
    }
}
