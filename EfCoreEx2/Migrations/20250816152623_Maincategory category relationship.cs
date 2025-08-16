using Microsoft.EntityFrameworkCore.Migrations;

namespace EfCoreEx2.Migrations
{
    public partial class Maincategorycategoryrelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MainCategoryID",
                table: "CategoryTbl",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTbl_MainCategoryID",
                table: "CategoryTbl",
                column: "MainCategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl",
                column: "MainCategoryID",
                principalTable: "MainCategoryTbl",
                principalColumn: "MainCategoryID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl");

            migrationBuilder.DropIndex(
                name: "IX_CategoryTbl_MainCategoryID",
                table: "CategoryTbl");

            migrationBuilder.DropColumn(
                name: "MainCategoryID",
                table: "CategoryTbl");
        }
    }
}
