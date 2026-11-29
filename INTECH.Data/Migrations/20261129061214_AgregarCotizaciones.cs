using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129061214_AgregarCotizaciones : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Cotizaciones",
            columns: table => new
            {
                CotizacionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                SolicitudId = table.Column<int>(type: "int", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                ManoObra = table.Column<double>(type: "float", nullable: false),
                PorcentajeItbis = table.Column<double>(type: "float", nullable: false),
                Total = table.Column<double>(type: "float", nullable: false),
                FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: true),
                FechaRespuesta = table.Column<DateTime>(type: "datetime2", nullable: true),
                MotivoRechazo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cotizaciones", x => x.CotizacionId);
                table.ForeignKey(
                    name: "FK_Cotizaciones_Solicitudes_SolicitudId",
                    column: x => x.SolicitudId,
                    principalTable: "Solicitudes",
                    principalColumn: "SolicitudId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CotizacionesDetalle",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CotizacionId = table.Column<int>(type: "int", nullable: false),
                ArticuloId = table.Column<int>(type: "int", nullable: false),
                Cantidad = table.Column<int>(type: "int", nullable: false),
                Precio = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CotizacionesDetalle", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_CotizacionesDetalle_Articulos_ArticuloId",
                    column: x => x.ArticuloId,
                    principalTable: "Articulos",
                    principalColumn: "ArticuloId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CotizacionesDetalle_Cotizaciones_CotizacionId",
                    column: x => x.CotizacionId,
                    principalTable: "Cotizaciones",
                    principalColumn: "CotizacionId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cotizaciones_SolicitudId",
            table: "Cotizaciones",
            column: "SolicitudId");

        migrationBuilder.CreateIndex(
            name: "IX_CotizacionesDetalle_ArticuloId",
            table: "CotizacionesDetalle",
            column: "ArticuloId");

        migrationBuilder.CreateIndex(
            name: "IX_CotizacionesDetalle_CotizacionId",
            table: "CotizacionesDetalle",
            column: "CotizacionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CotizacionesDetalle");

        migrationBuilder.DropTable(
            name: "Cotizaciones");
    }
}
