using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodersBuilder.EM.Migrations
{
    /// <inheritdoc />
    public partial class Created_Class_Entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AppGroups",
                table: "AppGroups");

            migrationBuilder.RenameTable(
                name: "AppGroups",
                newName: "AppClasses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppClasses",
                table: "AppClasses",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppClasses",
                table: "AppClasses");

            migrationBuilder.RenameTable(
                name: "AppClasses",
                newName: "AppGroups");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppGroups",
                table: "AppGroups",
                column: "Id");
        }
    }
}
