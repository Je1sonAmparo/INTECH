using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129035022_AgregarInventarioEntradasProveedores : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CategoriasArticulos",
            columns: table => new
            {
                CategoriaArticuloId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategoriasArticulos", x => x.CategoriaArticuloId);
            });

        migrationBuilder.CreateTable(
            name: "Proveedores",
            columns: table => new
            {
                ProveedorId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                RncCedula = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Telefono = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Proveedores", x => x.ProveedorId);
            });

        migrationBuilder.CreateTable(
            name: "Articulos",
            columns: table => new
            {
                ArticuloId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CategoriaArticuloId = table.Column<int>(type: "int", nullable: false),
                Codigo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CodigoBarra = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Existencia = table.Column<int>(type: "int", nullable: false),
                Precio = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Articulos", x => x.ArticuloId);
                table.ForeignKey(
                    name: "FK_Articulos_CategoriasArticulos_CategoriaArticuloId",
                    column: x => x.CategoriaArticuloId,
                    principalTable: "CategoriasArticulos",
                    principalColumn: "CategoriaArticuloId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Entradas",
            columns: table => new
            {
                EntradaId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                ProveedorId = table.Column<int>(type: "int", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Concepto = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Total = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Entradas", x => x.EntradaId);
                table.ForeignKey(
                    name: "FK_Entradas_Proveedores_ProveedorId",
                    column: x => x.ProveedorId,
                    principalTable: "Proveedores",
                    principalColumn: "ProveedorId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EntradasDetalle",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EntradaId = table.Column<int>(type: "int", nullable: false),
                ArticuloId = table.Column<int>(type: "int", nullable: false),
                Cantidad = table.Column<int>(type: "int", nullable: false),
                Costo = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EntradasDetalle", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_EntradasDetalle_Articulos_ArticuloId",
                    column: x => x.ArticuloId,
                    principalTable: "Articulos",
                    principalColumn: "ArticuloId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EntradasDetalle_Entradas_EntradaId",
                    column: x => x.EntradaId,
                    principalTable: "Entradas",
                    principalColumn: "EntradaId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "CategoriasArticulos",
            columns: new[] { "CategoriaArticuloId", "Nombre" },
            values: new object[,]
            {
                { 1, "Materiales" },
                { 2, "Equipos" }
            });

        migrationBuilder.InsertData(
            table: "Articulos",
            columns: new[] { "ArticuloId", "CategoriaArticuloId", "Codigo", "CodigoBarra", "Existencia", "IsDeleted", "Nombre", "Precio" },
            values: new object[,]
            {
                { 1, 1, "ART-001", null, 500, false, "Cable de Cobre", 15.0 },
                { 2, 2, "ART-002", null, 10, false, "Transformador 50kVA", 25000.0 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Articulos_CategoriaArticuloId",
            table: "Articulos",
            column: "CategoriaArticuloId");

        migrationBuilder.CreateIndex(
            name: "IX_Entradas_ProveedorId",
            table: "Entradas",
            column: "ProveedorId");

        migrationBuilder.CreateIndex(
            name: "IX_EntradasDetalle_ArticuloId",
            table: "EntradasDetalle",
            column: "ArticuloId");

        migrationBuilder.CreateIndex(
            name: "IX_EntradasDetalle_EntradaId",
            table: "EntradasDetalle",
            column: "EntradaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EntradasDetalle");

        migrationBuilder.DropTable(
            name: "Articulos");

        migrationBuilder.DropTable(
            name: "Entradas");

        migrationBuilder.DropTable(
            name: "CategoriasArticulos");

        migrationBuilder.DropTable(
            name: "Proveedores");
    }
}
