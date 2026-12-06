using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kiki.Common.Data.Migrations;

/// <inheritdoc />
public partial class _20261206173734_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "kitchens",
            columns: table => new
            {
                id = table.Column<string>(type: "TEXT", nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_kitchens", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "time_entries",
            columns: table => new
            {
                id = table.Column<string>(type: "TEXT", nullable: false),
                description = table.Column<string>(type: "TEXT", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_time_entries", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "todos",
            columns: table => new
            {
                id = table.Column<string>(type: "TEXT", nullable: false),
                description = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                completed = table.Column<bool>(type: "INTEGER", nullable: false),
                priority = table.Column<int>(type: "INTEGER", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                completed_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_todos", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "workspaces",
            columns: table => new
            {
                id = table.Column<string>(type: "TEXT", nullable: false),
                name = table.Column<string>(type: "TEXT", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_workspaces", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_kitchens_name",
            table: "kitchens",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_todos_description",
            table: "todos",
            column: "description");

        migrationBuilder.CreateIndex(
            name: "IX_todos_priority",
            table: "todos",
            column: "priority");

        migrationBuilder.CreateIndex(
            name: "IX_workspaces_name",
            table: "workspaces",
            column: "name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "kitchens");

        migrationBuilder.DropTable(
            name: "time_entries");

        migrationBuilder.DropTable(
            name: "todos");

        migrationBuilder.DropTable(
            name: "workspaces");
    }
}
