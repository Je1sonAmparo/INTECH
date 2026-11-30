using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261130162129_AgregarDescripcionMarcaYCategoriasFijas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Descripcion",
            table: "Servicios",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Descripcion",
            table: "Articulos",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Marca",
            table: "Articulos",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.InsertData(
            table: "CategoriasArticulos",
            columns: new[] { "CategoriaArticuloId", "Nombre" },
            values: new object[,]
            {
                { 1, "Cables" },
                { 2, "Equipos" },
                { 3, "Tuberías y accesorios" },
                { 4, "Protección eléctrica" },
                { 5, "Refrigeración" },
                { 6, "Lubricantes y combustibles" },
                { 7, "Limpieza" },
                { 8, "Insumos" }
            });

        migrationBuilder.InsertData(
            table: "CategoriasServicios",
            columns: new[] { "CategoriaServicioId", "Nombre" },
            values: new object[,]
            {
                { 1, "Instalación" },
                { 2, "Mantenimiento" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "CategoriasArticulos",
            keyColumn: "CategoriaArticuloId",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "CategoriasServicios",
            keyColumn: "CategoriaServicioId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "CategoriasServicios",
            keyColumn: "CategoriaServicioId",
            keyValue: 2);

        migrationBuilder.DropColumn(
            name: "Descripcion",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "Descripcion",
            table: "Articulos");

        migrationBuilder.DropColumn(
            name: "Marca",
            table: "Articulos");
    }
}
