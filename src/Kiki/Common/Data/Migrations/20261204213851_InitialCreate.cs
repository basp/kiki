using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kiki.Common.Data.Migrations;

/// <inheritdoc />
public partial class _20261204213851_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Todos",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                title = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                completed = table.Column<bool>(type: "INTEGER", nullable: false),
                priority = table.Column<int>(type: "INTEGER", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                completed_at = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Todos", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Todos_priority",
            table: "Todos",
            column: "priority");

        migrationBuilder.CreateIndex(
            name: "IX_Todos_title",
            table: "Todos",
            column: "title");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Todos");
    }
}
