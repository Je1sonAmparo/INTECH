using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261130024602_CotizacionPorServicio : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<double>(
            name: "Precio",
            table: "Servicios",
            type: "float",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<int>(
            name: "ServicioId",
            table: "CotizacionesDetalle",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "CotizacionesServicios",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CotizacionId = table.Column<int>(type: "int", nullable: false),
                ServicioId = table.Column<int>(type: "int", nullable: false),
                Precio = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CotizacionesServicios", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_CotizacionesServicios_Cotizaciones_CotizacionId",
                    column: x => x.CotizacionId,
                    principalTable: "Cotizaciones",
                    principalColumn: "CotizacionId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CotizacionesServicios_Servicios_ServicioId",
                    column: x => x.ServicioId,
                    principalTable: "Servicios",
                    principalColumn: "ServicioId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql(
            "UPDATE d SET ServicioId = (SELECT TOP 1 sd.ServicioId FROM SolicitudesDetalle sd INNER JOIN Cotizaciones c ON c.SolicitudId = sd.SolicitudId WHERE c.CotizacionId = d.CotizacionId ORDER BY sd.DetalleId) FROM CotizacionesDetalle d;");

        migrationBuilder.Sql(
            "INSERT INTO CotizacionesServicios (CotizacionId, ServicioId, Precio) SELECT c.CotizacionId, sd.ServicioId, ROUND(c.ManoObra / (SELECT SUM(x.Cantidad) FROM SolicitudesDetalle x WHERE x.SolicitudId = c.SolicitudId), 2) FROM Cotizaciones c INNER JOIN SolicitudesDetalle sd ON sd.SolicitudId = c.SolicitudId;");

        migrationBuilder.DropColumn(
            name: "ManoObra",
            table: "Cotizaciones");

        migrationBuilder.CreateIndex(
            name: "IX_CotizacionesDetalle_ServicioId",
            table: "CotizacionesDetalle",
            column: "ServicioId");

        migrationBuilder.CreateIndex(
            name: "IX_CotizacionesServicios_CotizacionId",
            table: "CotizacionesServicios",
            column: "CotizacionId");

        migrationBuilder.CreateIndex(
            name: "IX_CotizacionesServicios_ServicioId",
            table: "CotizacionesServicios",
            column: "ServicioId");

        migrationBuilder.AddForeignKey(
            name: "FK_CotizacionesDetalle_Servicios_ServicioId",
            table: "CotizacionesDetalle",
            column: "ServicioId",
            principalTable: "Servicios",
            principalColumn: "ServicioId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CotizacionesDetalle_Servicios_ServicioId",
            table: "CotizacionesDetalle");

        migrationBuilder.DropTable(
            name: "CotizacionesServicios");

        migrationBuilder.DropIndex(
            name: "IX_CotizacionesDetalle_ServicioId",
            table: "CotizacionesDetalle");

        migrationBuilder.DropColumn(
            name: "Precio",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "ServicioId",
            table: "CotizacionesDetalle");

        migrationBuilder.AddColumn<double>(
            name: "ManoObra",
            table: "Cotizaciones",
            type: "float",
            nullable: false,
            defaultValue: 0.0);
    }
}
