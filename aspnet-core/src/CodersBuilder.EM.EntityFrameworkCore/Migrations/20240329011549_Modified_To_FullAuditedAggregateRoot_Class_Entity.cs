using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodersBuilder.EM.Migrations
{
    /// <inheritdoc />
    public partial class Modified_To_FullAuditedAggregateRoot_Class_Entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConcurrencyStamp",
                table: "AppClasses",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "AppClasses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "AppClasses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeleterId",
                table: "AppClasses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "AppClasses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraProperties",
                table: "AppClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AppClasses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "AppClasses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifierId",
                table: "AppClasses",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConcurrencyStamp",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "DeleterId",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "ExtraProperties",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "AppClasses");

            migrationBuilder.DropColumn(
                name: "LastModifierId",
                table: "AppClasses");
        }
    }
}
