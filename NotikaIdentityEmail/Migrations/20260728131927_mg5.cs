using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotikaIdentityEmail.Migrations
{
    /// <inheritdoc />
    public partial class mg5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Categories_CategoryId",
                table: "Messages");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Messages",
                newName: "CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_CategoryId",
                table: "Messages",
                newName: "IX_Messages_CategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Categories_CategoryID",
                table: "Messages",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Categories_CategoryID",
                table: "Messages");

            migrationBuilder.RenameColumn(
                name: "CategoryID",
                table: "Messages",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_CategoryID",
                table: "Messages",
                newName: "IX_Messages_CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Categories_CategoryId",
                table: "Messages",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
