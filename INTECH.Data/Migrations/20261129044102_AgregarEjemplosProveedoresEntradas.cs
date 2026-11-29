using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129044102_AgregarEjemplosProveedoresEntradas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Proveedores",
            columns: new[] { "ProveedorId", "Correo", "Direccion", "IsDeleted", "Nombre", "RncCedula", "Telefono" },
            values: new object[,]
            {
                { 1, "ventas@electricacibao.com", "Av. Estrella Sadhalá #45, Santiago", false, "Distribuidora Eléctrica del Cibao", "131234567", "8095551234" },
                { 2, "compras@ferreindustrial.com", "Calle del Sol #120, Santiago", false, "Ferretería Industrial Santiago", "101987654", "8295559876" }
            });

        migrationBuilder.InsertData(
            table: "Entradas",
            columns: new[] { "EntradaId", "Concepto", "Fecha", "IsDeleted", "ProveedorId", "Total" },
            values: new object[,]
            {
                { 1, "Compra de cable de cobre para instalaciones", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 3600.0 },
                { 2, "Compra de cable y transformadores", new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, 115200.0 }
            });

        migrationBuilder.InsertData(
            table: "EntradasDetalle",
            columns: new[] { "DetalleId", "ArticuloId", "Cantidad", "Costo", "EntradaId" },
            values: new object[,]
            {
                { 1, 1, 300, 12.0, 1 },
                { 2, 1, 100, 12.0, 2 },
                { 3, 2, 5, 22800.0, 2 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "EntradasDetalle",
            keyColumn: "DetalleId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "EntradasDetalle",
            keyColumn: "DetalleId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "EntradasDetalle",
            keyColumn: "DetalleId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Entradas",
            keyColumn: "EntradaId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Entradas",
            keyColumn: "EntradaId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Proveedores",
            keyColumn: "ProveedorId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Proveedores",
            keyColumn: "ProveedorId",
            keyValue: 2);
    }
}
