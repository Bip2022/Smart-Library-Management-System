using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryMgntSystem.Migrations
{
    /// <inheritdoc />
    public partial class Memberdbset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookIssue_Books_BookId",
                table: "BookIssue");

            migrationBuilder.DropForeignKey(
                name: "FK_BookIssue_Member_MemberId",
                table: "BookIssue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Member",
                table: "Member");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookIssue",
                table: "BookIssue");

            migrationBuilder.RenameTable(
                name: "Member",
                newName: "Members");

            migrationBuilder.RenameTable(
                name: "BookIssue",
                newName: "BookIssues");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssue_MemberId",
                table: "BookIssues",
                newName: "IX_BookIssues_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssue_BookId",
                table: "BookIssues",
                newName: "IX_BookIssues_BookId");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Members",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookIssues",
                table: "BookIssues",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Books_BookId",
                table: "BookIssues",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Members_MemberId",
                table: "BookIssues",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookIssues_Books_BookId",
                table: "BookIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_BookIssues_Members_MemberId",
                table: "BookIssues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookIssues",
                table: "BookIssues");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "Member");

            migrationBuilder.RenameTable(
                name: "BookIssues",
                newName: "BookIssue");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssues_MemberId",
                table: "BookIssue",
                newName: "IX_BookIssue_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssues_BookId",
                table: "BookIssue",
                newName: "IX_BookIssue_BookId");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Member",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Member",
                table: "Member",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookIssue",
                table: "BookIssue",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssue_Books_BookId",
                table: "BookIssue",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssue_Member_MemberId",
                table: "BookIssue",
                column: "MemberId",
                principalTable: "Member",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
