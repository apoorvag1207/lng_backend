using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lng_api.Migrations
{
    public partial class Updated_Articles_Tbl_To_Hold_FileData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Articles_Url",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ArticleSource",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "Articles");

            migrationBuilder.RenameColumn(
                name: "ArticleContent",
                table: "Articles",
                newName: "FileName");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
                name: "FileData",
                table: "Articles",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "Articles",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "FileData",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "Articles");

            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "Articles",
                newName: "ArticleContent");

            migrationBuilder.AddColumn<string>(
                name: "ArticleSource",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "Articles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Url",
                table: "Articles",
                column: "Url");
        }
    }
}
