using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sheep.Migrations
{
    public partial class AddSheepVaccinations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Barns_BarnId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Barns_AspNetUsers_EmployeeId",
                table: "Barns");

            migrationBuilder.DropIndex(
                name: "IX_Barns_EmployeeId",
                table: "Barns");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Barns");

            migrationBuilder.CreateTable(
                name: "SheepVaccinations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SheepId = table.Column<int>(type: "int", nullable: false),
                    VaccineName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AdministeredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SheepVaccinations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SheepVaccinations_Sheep_SheepId",
                        column: x => x.SheepId,
                        principalTable: "Sheep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers",
                column: "BarnId",
                unique: true,
                filter: "[BarnId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SheepVaccinations_SheepId",
                table: "SheepVaccinations",
                column: "SheepId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Barns_BarnId",
                table: "AspNetUsers",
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

            migrationBuilder.DropTable(
                name: "SheepVaccinations");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "Barns",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Barns_EmployeeId",
                table: "Barns",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_BarnId",
                table: "AspNetUsers",
                column: "BarnId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Barns_BarnId",
                table: "AspNetUsers",
                column: "BarnId",
                principalTable: "Barns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Barns_AspNetUsers_EmployeeId",
                table: "Barns",
                column: "EmployeeId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
