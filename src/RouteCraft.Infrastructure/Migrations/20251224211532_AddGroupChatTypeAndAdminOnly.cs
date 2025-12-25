using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteCraft.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupChatTypeAndAdminOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChatType",
                table: "GroupChats",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdminOnly",
                table: "GroupChats",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChatType",
                table: "GroupChats");

            migrationBuilder.DropColumn(
                name: "IsAdminOnly",
                table: "GroupChats");
        }
    }
}
