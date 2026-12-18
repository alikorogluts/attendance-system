using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WepApi.Migrations
{
    public partial class updateForgetPasswordv3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForgetPaswordCode",
                table: "Teachers",
                newName: "ForgetPasswordCode");

            migrationBuilder.RenameColumn(
                name: "ForgetPaswordCode",
                table: "Students",
                newName: "ForgetPasswordCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForgetPasswordCode",
                table: "Teachers",
                newName: "ForgetPaswordCode");

            migrationBuilder.RenameColumn(
                name: "ForgetPasswordCode",
                table: "Students",
                newName: "ForgetPaswordCode");
        }
    }
}
