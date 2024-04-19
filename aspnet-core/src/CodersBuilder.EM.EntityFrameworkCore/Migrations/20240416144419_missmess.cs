using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodersBuilder.EM.Migrations
{
    /// <inheritdoc />
    public partial class missmess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassGroups_AppClasses_ClassId",
                table: "ClassGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassGroups_AppGroups_GroupId",
                table: "ClassGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClassGroups",
                table: "ClassGroups");

            migrationBuilder.RenameTable(
                name: "ClassGroups",
                newName: "AppClassGroups");

            migrationBuilder.RenameIndex(
                name: "IX_ClassGroups_GroupId",
                table: "AppClassGroups",
                newName: "IX_AppClassGroups_GroupId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AppGroups",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "ConcurrencyStamp",
                table: "AppGroups",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "AppGroups",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "AppGroups",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraProperties",
                table: "AppGroups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "AppGroups",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifierId",
                table: "AppGroups",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppClassGroups",
                table: "AppClassGroups",
                columns: new[] { "ClassId", "GroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_AppGroups_Name",
                table: "AppGroups",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppClasses_Name",
                table: "AppClasses",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppClassGroups_ClassId_GroupId",
                table: "AppClassGroups",
                columns: new[] { "ClassId", "GroupId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AppClassGroups_AppClasses_ClassId",
                table: "AppClassGroups",
                column: "ClassId",
                principalTable: "AppClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppClassGroups_AppGroups_GroupId",
                table: "AppClassGroups",
                column: "GroupId",
                principalTable: "AppGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppClassGroups_AppClasses_ClassId",
                table: "AppClassGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_AppClassGroups_AppGroups_GroupId",
                table: "AppClassGroups");

            migrationBuilder.DropIndex(
                name: "IX_AppGroups_Name",
                table: "AppGroups");

            migrationBuilder.DropIndex(
                name: "IX_AppClasses_Name",
                table: "AppClasses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppClassGroups",
                table: "AppClassGroups");

            migrationBuilder.DropIndex(
                name: "IX_AppClassGroups_ClassId_GroupId",
                table: "AppClassGroups");

            migrationBuilder.DropColumn(
                name: "ConcurrencyStamp",
                table: "AppGroups");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "AppGroups");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "AppGroups");

            migrationBuilder.DropColumn(
                name: "ExtraProperties",
                table: "AppGroups");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "AppGroups");

            migrationBuilder.DropColumn(
                name: "LastModifierId",
                table: "AppGroups");

            migrationBuilder.RenameTable(
                name: "AppClassGroups",
                newName: "ClassGroups");

            migrationBuilder.RenameIndex(
                name: "IX_AppClassGroups_GroupId",
                table: "ClassGroups",
                newName: "IX_ClassGroups_GroupId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AppGroups",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClassGroups",
                table: "ClassGroups",
                columns: new[] { "ClassId", "GroupId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ClassGroups_AppClasses_ClassId",
                table: "ClassGroups",
                column: "ClassId",
                principalTable: "AppClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassGroups_AppGroups_GroupId",
                table: "ClassGroups",
                column: "GroupId",
                principalTable: "AppGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
