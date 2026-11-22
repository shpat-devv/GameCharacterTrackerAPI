using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameCharacterTrackerApi.Migrations
{
    /// <inheritdoc />
    public partial class UserForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "GameCharacters",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "GameCharacters");
        }
    }
}
