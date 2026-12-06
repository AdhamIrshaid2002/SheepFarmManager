using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sheep.Migrations
{
    public partial class AddBarnIdToFarmExpenses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BarnId",
                table: "FarmExpenses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FarmExpenses_BarnId",
                table: "FarmExpenses",
                column: "BarnId");

            migrationBuilder.AddForeignKey(
                name: "FK_FarmExpenses_Barns_BarnId",
                table: "FarmExpenses",
                column: "BarnId",
                principalTable: "Barns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FarmExpenses_Barns_BarnId",
                table: "FarmExpenses");

            migrationBuilder.DropIndex(
                name: "IX_FarmExpenses_BarnId",
                table: "FarmExpenses");

            migrationBuilder.DropColumn(
                name: "BarnId",
                table: "FarmExpenses");
        }
    }
}
