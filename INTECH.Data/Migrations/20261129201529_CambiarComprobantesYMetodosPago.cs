using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129201529_CambiarComprobantesYMetodosPago : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 4);

        migrationBuilder.UpdateData(
            table: "MetodosPago",
            keyColumn: "MetodoPagoId",
            keyValue: 3,
            column: "Nombre",
            value: "Cheque");

        migrationBuilder.UpdateData(
            table: "MetodosPago",
            keyColumn: "MetodoPagoId",
            keyValue: 4,
            column: "Nombre",
            value: "Tarjeta de Crédito");

        migrationBuilder.UpdateData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 1,
            column: "Nombre",
            value: "Factura de consumo (B02 / E32)");

        migrationBuilder.UpdateData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 2,
            column: "Nombre",
            value: "Comprobante de Crédito Fiscal (B01 / E31)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "MetodosPago",
            keyColumn: "MetodoPagoId",
            keyValue: 3,
            column: "Nombre",
            value: "Tarjeta");

        migrationBuilder.UpdateData(
            table: "MetodosPago",
            keyColumn: "MetodoPagoId",
            keyValue: 4,
            column: "Nombre",
            value: "Cheque");

        migrationBuilder.UpdateData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 1,
            column: "Nombre",
            value: "Consumidor final");

        migrationBuilder.UpdateData(
            table: "TiposComprobantes",
            keyColumn: "TipoComprobanteId",
            keyValue: 2,
            column: "Nombre",
            value: "Crédito fiscal");

        migrationBuilder.InsertData(
            table: "TiposComprobantes",
            columns: new[] { "TipoComprobanteId", "Nombre" },
            values: new object[,]
            {
                { 3, "Gubernamental" },
                { 4, "Régimen especial" }
            });
    }
}
