using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteCraft.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGroupSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Groups_ActivityTypes_ActivityTypeID",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Groups_ActivityTypeID",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "ActivityTypeID",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "GroupEvents");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "GroupEvents");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "GroupEvents");

            migrationBuilder.DropColumn(
                name: "MaxParticipants",
                table: "GroupEvents");

            // Add CreatorId column as nullable first
            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "Groups",
                type: "nvarchar(450)",
                nullable: true);

            // Update existing Groups with a valid CreatorId (use first admin user or first user)
            migrationBuilder.Sql(@"
                UPDATE Groups 
                SET CreatorId = (SELECT TOP 1 Id FROM Users WHERE IsActive = 1 ORDER BY Id)
                WHERE CreatorId IS NULL;
            ");

            // Now make CreatorId NOT NULL
            migrationBuilder.AlterColumn<string>(
                name: "CreatorId",
                table: "Groups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Groups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TravelPlanID",
                table: "GroupEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_CreatorId",
                table: "Groups",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupEvents_TravelPlanID",
                table: "GroupEvents",
                column: "TravelPlanID");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupEvents_TravelPlans_TravelPlanID",
                table: "GroupEvents",
                column: "TravelPlanID",
                principalTable: "TravelPlans",
                principalColumn: "TravelPlanID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Users_CreatorId",
                table: "Groups",
                column: "CreatorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupEvents_TravelPlans_TravelPlanID",
                table: "GroupEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Users_CreatorId",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Groups_CreatorId",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_GroupEvents_TravelPlanID",
                table: "GroupEvents");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "TravelPlanID",
                table: "GroupEvents");

            migrationBuilder.AddColumn<int>(
                name: "ActivityTypeID",
                table: "Groups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "GroupEvents",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "GroupEvents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "GroupEvents",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxParticipants",
                table: "GroupEvents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ActivityTypeID",
                table: "Groups",
                column: "ActivityTypeID");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_ActivityTypes_ActivityTypeID",
                table: "Groups",
                column: "ActivityTypeID",
                principalTable: "ActivityTypes",
                principalColumn: "ActivityTypeID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
