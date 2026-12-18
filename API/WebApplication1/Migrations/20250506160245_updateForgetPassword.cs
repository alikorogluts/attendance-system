using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WepApi.Migrations
{
    public partial class updateForgetPassword : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_studentFCMTokens_Students_StudentId",
                table: "studentFCMTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_studentFCMTokens",
                table: "studentFCMTokens");

            migrationBuilder.RenameTable(
                name: "studentFCMTokens",
                newName: "StudentFCMTokens");

            migrationBuilder.RenameIndex(
                name: "IX_studentFCMTokens_StudentId",
                table: "StudentFCMTokens",
                newName: "IX_StudentFCMTokens_StudentId");

            migrationBuilder.AddColumn<string>(
                name: "ForgetPaswordCode",
                table: "Teachers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ForgetPaswordCode",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentFCMTokens",
                table: "StudentFCMTokens",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ForgetPasswordSite",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForgetPasswordSite", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFCMTokens_Students_StudentId",
                table: "StudentFCMTokens",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFCMTokens_Students_StudentId",
                table: "StudentFCMTokens");

            migrationBuilder.DropTable(
                name: "ForgetPasswordSite");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentFCMTokens",
                table: "StudentFCMTokens");

            migrationBuilder.DropColumn(
                name: "ForgetPaswordCode",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "ForgetPaswordCode",
                table: "Students");

            migrationBuilder.RenameTable(
                name: "StudentFCMTokens",
                newName: "studentFCMTokens");

            migrationBuilder.RenameIndex(
                name: "IX_StudentFCMTokens_StudentId",
                table: "studentFCMTokens",
                newName: "IX_studentFCMTokens_StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_studentFCMTokens",
                table: "studentFCMTokens",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_studentFCMTokens_Students_StudentId",
                table: "studentFCMTokens",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
