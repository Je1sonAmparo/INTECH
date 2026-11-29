using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129200812_AgregarCobros : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MetodosPago",
            columns: table => new
            {
                MetodoPagoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MetodosPago", x => x.MetodoPagoId);
            });

        migrationBuilder.CreateTable(
            name: "TiposComprobantes",
            columns: table => new
            {
                TipoComprobanteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TiposComprobantes", x => x.TipoComprobanteId);
            });

        migrationBuilder.CreateTable(
            name: "Cobros",
            columns: table => new
            {
                CobroId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                CotizacionId = table.Column<int>(type: "int", nullable: false),
                TipoComprobanteId = table.Column<int>(type: "int", nullable: false),
                Monto = table.Column<double>(type: "float", nullable: false),
                FechaFinalizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cobros", x => x.CobroId);
                table.ForeignKey(
                    name: "FK_Cobros_Cotizaciones_CotizacionId",
                    column: x => x.CotizacionId,
                    principalTable: "Cotizaciones",
                    principalColumn: "CotizacionId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Cobros_TiposComprobantes_TipoComprobanteId",
                    column: x => x.TipoComprobanteId,
                    principalTable: "TiposComprobantes",
                    principalColumn: "TipoComprobanteId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CobrosDetalle",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CobroId = table.Column<int>(type: "int", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                MetodoPagoId = table.Column<int>(type: "int", nullable: false),
                Monto = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CobrosDetalle", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_CobrosDetalle_Cobros_CobroId",
                    column: x => x.CobroId,
                    principalTable: "Cobros",
                    principalColumn: "CobroId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CobrosDetalle_MetodosPago_MetodoPagoId",
                    column: x => x.MetodoPagoId,
                    principalTable: "MetodosPago",
                    principalColumn: "MetodoPagoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "MetodosPago",
            columns: new[] { "MetodoPagoId", "Nombre" },
            values: new object[,]
            {
                { 1, "Efectivo" },
                { 2, "Transferencia" },
                { 3, "Tarjeta" },
                { 4, "Cheque" }
            });

        migrationBuilder.InsertData(
            table: "TiposComprobantes",
            columns: new[] { "TipoComprobanteId", "Nombre" },
            values: new object[,]
            {
                { 1, "Consumidor final" },
                { 2, "Crédito fiscal" },
                { 3, "Gubernamental" },
                { 4, "Régimen especial" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cobros_CotizacionId",
            table: "Cobros",
            column: "CotizacionId");

        migrationBuilder.CreateIndex(
            name: "IX_Cobros_TipoComprobanteId",
            table: "Cobros",
            column: "TipoComprobanteId");

        migrationBuilder.CreateIndex(
            name: "IX_CobrosDetalle_CobroId",
            table: "CobrosDetalle",
            column: "CobroId");

        migrationBuilder.CreateIndex(
            name: "IX_CobrosDetalle_MetodoPagoId",
            table: "CobrosDetalle",
            column: "MetodoPagoId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CobrosDetalle");

        migrationBuilder.DropTable(
            name: "Cobros");

        migrationBuilder.DropTable(
            name: "MetodosPago");

        migrationBuilder.DropTable(
            name: "TiposComprobantes");
    }
}
