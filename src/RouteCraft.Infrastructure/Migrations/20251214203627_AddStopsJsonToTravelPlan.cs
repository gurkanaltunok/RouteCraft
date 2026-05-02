using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteCraft.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStopsJsonToTravelPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StopsJson",
                table: "TravelPlans",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StopsJson",
                table: "TravelPlans");
        }
    }
}
