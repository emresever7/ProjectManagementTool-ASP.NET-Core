using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CapstoneProjectV6.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBoardUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BoardUsers_AspNetUsers_UserId",
                table: "BoardUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_BoardUsers_AspNetUsers_UserId",
                table: "BoardUsers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BoardUsers_AspNetUsers_UserId",
                table: "BoardUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_BoardUsers_AspNetUsers_UserId",
                table: "BoardUsers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
