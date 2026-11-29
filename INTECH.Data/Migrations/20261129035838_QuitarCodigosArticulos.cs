using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129035838_QuitarCodigosArticulos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Codigo",
            table: "Articulos");

        migrationBuilder.DropColumn(
            name: "CodigoBarra",
            table: "Articulos");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Codigo",
            table: "Articulos",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "CodigoBarra",
            table: "Articulos",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: true);

        migrationBuilder.UpdateData(
            table: "Articulos",
            keyColumn: "ArticuloId",
            keyValue: 1,
            columns: new[] { "Codigo", "CodigoBarra" },
            values: new object[] { "ART-001", null });

        migrationBuilder.UpdateData(
            table: "Articulos",
            keyColumn: "ArticuloId",
            keyValue: 2,
            columns: new[] { "Codigo", "CodigoBarra" },
            values: new object[] { "ART-002", null });
    }
}
