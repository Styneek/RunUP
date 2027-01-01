using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RunUp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteJson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RouteJson",
                table: "Distances",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RouteJson",
                table: "Distances");
        }
    }
}
