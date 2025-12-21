using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteCraft.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoverImageUrlAndCreatedAtToTravelPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "TravelPlans",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "TravelPlans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                table: "TravelPlans");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "TravelPlans");
        }
    }
}
