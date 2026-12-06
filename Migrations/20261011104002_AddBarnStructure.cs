using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sheep.Migrations
{
    public partial class AddBarnStructure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BarnId",
                table: "Sheep",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BarnId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Barns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Barns_AspNetUsers_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sheep_BarnId_TagNumber",
                table: "Sheep",
                columns: new[] { "BarnId", "TagNumber" },
                unique: true,
                filter: "[BarnId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers",
                column: "BarnId");

            migrationBuilder.CreateIndex(
                name: "IX_Barns_EmployeeId",
                table: "Barns",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Barns_BarnId",
                table: "AspNetUsers",
                column: "BarnId",
                principalTable: "Barns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sheep_Barns_BarnId",
                table: "Sheep",
                column: "BarnId",
                principalTable: "Barns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Barns_BarnId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Sheep_Barns_BarnId",
                table: "Sheep");

            migrationBuilder.DropTable(
                name: "Barns");

            migrationBuilder.DropIndex(
                name: "IX_Sheep_BarnId_TagNumber",
                table: "Sheep");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "BarnId",
                table: "Sheep");

            migrationBuilder.DropColumn(
                name: "BarnId",
                table: "AspNetUsers");
        }
    }
}
