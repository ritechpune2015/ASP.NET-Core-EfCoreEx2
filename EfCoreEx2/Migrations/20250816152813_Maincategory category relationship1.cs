using Microsoft.EntityFrameworkCore.Migrations;

namespace EfCoreEx2.Migrations
{
    public partial class Maincategorycategoryrelationship1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl");

            migrationBuilder.AlterColumn<long>(
                name: "MainCategoryID",
                table: "CategoryTbl",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl",
                column: "MainCategoryID",
                principalTable: "MainCategoryTbl",
                principalColumn: "MainCategoryID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl");

            migrationBuilder.AlterColumn<long>(
                name: "MainCategoryID",
                table: "CategoryTbl",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTbl_MainCategoryTbl_MainCategoryID",
                table: "CategoryTbl",
                column: "MainCategoryID",
                principalTable: "MainCategoryTbl",
                principalColumn: "MainCategoryID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
