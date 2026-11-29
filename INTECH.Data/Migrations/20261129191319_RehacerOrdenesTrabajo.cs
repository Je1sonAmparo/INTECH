using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129191319_RehacerOrdenesTrabajo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrdenesTrabajo_Solicitudes_SolicitudId",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "InstruccionesCampo",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "Materiales",
            table: "OrdenesTrabajo");

        migrationBuilder.RenameColumn(
            name: "Tareas",
            table: "OrdenesTrabajo",
            newName: "Observaciones");

        migrationBuilder.RenameColumn(
            name: "SolicitudId",
            table: "OrdenesTrabajo",
            newName: "CotizacionId");

        migrationBuilder.RenameIndex(
            name: "IX_OrdenesTrabajo_SolicitudId",
            table: "OrdenesTrabajo",
            newName: "IX_OrdenesTrabajo_CotizacionId");

        migrationBuilder.AddColumn<DateTime>(
            name: "Fecha",
            table: "OrdenesTrabajo",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "FechaRealizacion",
            table: "OrdenesTrabajo",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<TimeOnly>(
            name: "HoraFin",
            table: "OrdenesTrabajo",
            type: "time",
            nullable: false,
            defaultValue: new TimeOnly(0, 0, 0));

        migrationBuilder.AddColumn<TimeOnly>(
            name: "HoraInicio",
            table: "OrdenesTrabajo",
            type: "time",
            nullable: false,
            defaultValue: new TimeOnly(0, 0, 0));

        migrationBuilder.CreateTable(
            name: "OrdenesTrabajoDetalle",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrdenTrabajoId = table.Column<int>(type: "int", nullable: false),
                ServicioId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdenesTrabajoDetalle", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_OrdenesTrabajoDetalle_OrdenesTrabajo_OrdenTrabajoId",
                    column: x => x.OrdenTrabajoId,
                    principalTable: "OrdenesTrabajo",
                    principalColumn: "OrdenTrabajoId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrdenesTrabajoDetalle_Servicios_ServicioId",
                    column: x => x.ServicioId,
                    principalTable: "Servicios",
                    principalColumn: "ServicioId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "OrdenesTrabajoTecnicos",
            columns: table => new
            {
                OrdenTrabajoTecnicoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrdenTrabajoId = table.Column<int>(type: "int", nullable: false),
                TecnicoId = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdenesTrabajoTecnicos", x => x.OrdenTrabajoTecnicoId);
                table.ForeignKey(
                    name: "FK_OrdenesTrabajoTecnicos_OrdenesTrabajo_OrdenTrabajoId",
                    column: x => x.OrdenTrabajoId,
                    principalTable: "OrdenesTrabajo",
                    principalColumn: "OrdenTrabajoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "FotosOrdenesTrabajo",
            columns: table => new
            {
                FotoOrdenTrabajoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DetalleId = table.Column<int>(type: "int", nullable: false),
                NombreArchivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TipoContenido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contenido = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FotosOrdenesTrabajo", x => x.FotoOrdenTrabajoId);
                table.ForeignKey(
                    name: "FK_FotosOrdenesTrabajo_OrdenesTrabajoDetalle_DetalleId",
                    column: x => x.DetalleId,
                    principalTable: "OrdenesTrabajoDetalle",
                    principalColumn: "DetalleId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FotosOrdenesTrabajo_DetalleId",
            table: "FotosOrdenesTrabajo",
            column: "DetalleId");

        migrationBuilder.CreateIndex(
            name: "IX_OrdenesTrabajoDetalle_OrdenTrabajoId",
            table: "OrdenesTrabajoDetalle",
            column: "OrdenTrabajoId");

        migrationBuilder.CreateIndex(
            name: "IX_OrdenesTrabajoDetalle_ServicioId",
            table: "OrdenesTrabajoDetalle",
            column: "ServicioId");

        migrationBuilder.CreateIndex(
            name: "IX_OrdenesTrabajoTecnicos_OrdenTrabajoId",
            table: "OrdenesTrabajoTecnicos",
            column: "OrdenTrabajoId");

        migrationBuilder.AddForeignKey(
            name: "FK_OrdenesTrabajo_Cotizaciones_CotizacionId",
            table: "OrdenesTrabajo",
            column: "CotizacionId",
            principalTable: "Cotizaciones",
            principalColumn: "CotizacionId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrdenesTrabajo_Cotizaciones_CotizacionId",
            table: "OrdenesTrabajo");

        migrationBuilder.DropTable(
            name: "FotosOrdenesTrabajo");

        migrationBuilder.DropTable(
            name: "OrdenesTrabajoTecnicos");

        migrationBuilder.DropTable(
            name: "OrdenesTrabajoDetalle");

        migrationBuilder.DropColumn(
            name: "Fecha",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "FechaRealizacion",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "HoraFin",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "HoraInicio",
            table: "OrdenesTrabajo");

        migrationBuilder.RenameColumn(
            name: "Observaciones",
            table: "OrdenesTrabajo",
            newName: "Tareas");

        migrationBuilder.RenameColumn(
            name: "CotizacionId",
            table: "OrdenesTrabajo",
            newName: "SolicitudId");

        migrationBuilder.RenameIndex(
            name: "IX_OrdenesTrabajo_CotizacionId",
            table: "OrdenesTrabajo",
            newName: "IX_OrdenesTrabajo_SolicitudId");

        migrationBuilder.AddColumn<string>(
            name: "InstruccionesCampo",
            table: "OrdenesTrabajo",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Materiales",
            table: "OrdenesTrabajo",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddForeignKey(
            name: "FK_OrdenesTrabajo_Solicitudes_SolicitudId",
            table: "OrdenesTrabajo",
            column: "SolicitudId",
            principalTable: "Solicitudes",
            principalColumn: "SolicitudId",
            onDelete: ReferentialAction.Cascade);
    }
}
