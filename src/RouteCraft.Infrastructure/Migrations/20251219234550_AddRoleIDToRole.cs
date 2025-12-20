using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteCraft.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleIDToRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add RoleID column as nullable first
            migrationBuilder.AddColumn<int>(
                name: "RoleID",
                table: "Roles",
                type: "int",
                nullable: true);

            // Update existing roles with RoleID values
            // Admin role gets RoleID = 2
            migrationBuilder.Sql(@"
                UPDATE Roles 
                SET RoleID = 2 
                WHERE NormalizedName = 'ADMIN' OR Name = 'Admin'
            ");

            // User role gets RoleID = 1 (if exists, otherwise it will be created in SeedData)
            migrationBuilder.Sql(@"
                UPDATE Roles 
                SET RoleID = 1 
                WHERE NormalizedName = 'USER' OR Name = 'User'
            ");

            // Set default RoleID for any remaining roles (shouldn't be any, but just in case)
            migrationBuilder.Sql(@"
                UPDATE Roles 
                SET RoleID = 1 
                WHERE RoleID IS NULL
            ");

            // Make RoleID NOT NULL now that all rows have values
            migrationBuilder.AlterColumn<int>(
                name: "RoleID",
                table: "Roles",
                type: "int",
                nullable: false,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "GroupEvents",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "GroupEvents",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoleID",
                table: "Roles");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "GroupEvents",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "GroupEvents",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8,
                oldNullable: true);
        }
    }
}
