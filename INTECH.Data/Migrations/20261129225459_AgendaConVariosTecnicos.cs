using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129225459_AgendaConVariosTecnicos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agendas_Solicitudes_SolicitudId",
            table: "Agendas");

        migrationBuilder.AddColumn<string>(
            name: "ObservacionesCliente",
            table: "OrdenesTrabajo",
            type: "nvarchar(1000)",
            maxLength: 1000,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AlterColumn<int>(
            name: "SolicitudId",
            table: "Agendas",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<int>(
            name: "OrdenTrabajoId",
            table: "Agendas",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "AgendasTecnicos",
            columns: table => new
            {
                AgendaTecnicoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AgendaId = table.Column<int>(type: "int", nullable: false),
                TecnicoId = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgendasTecnicos", x => x.AgendaTecnicoId);
                table.ForeignKey(
                    name: "FK_AgendasTecnicos_Agendas_AgendaId",
                    column: x => x.AgendaId,
                    principalTable: "Agendas",
                    principalColumn: "AgendaId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Agendas_OrdenTrabajoId",
            table: "Agendas",
            column: "OrdenTrabajoId");

        migrationBuilder.CreateIndex(
            name: "IX_AgendasTecnicos_AgendaId",
            table: "AgendasTecnicos",
            column: "AgendaId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendas_OrdenesTrabajo_OrdenTrabajoId",
            table: "Agendas",
            column: "OrdenTrabajoId",
            principalTable: "OrdenesTrabajo",
            principalColumn: "OrdenTrabajoId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendas_Solicitudes_SolicitudId",
            table: "Agendas",
            column: "SolicitudId",
            principalTable: "Solicitudes",
            principalColumn: "SolicitudId");

        migrationBuilder.Sql(@"
INSERT INTO AgendasTecnicos (AgendaId, TecnicoId)
SELECT AgendaId, TecnicoId FROM Agendas
WHERE TecnicoId IS NOT NULL AND TecnicoId <> '';

INSERT INTO Agendas (IsDeleted, SolicitudId, OrdenTrabajoId, Fecha, HoraInicio, HoraFin)
SELECT IsDeleted, NULL, OrdenTrabajoId, Fecha, HoraInicio, HoraFin FROM OrdenesTrabajo;

INSERT INTO AgendasTecnicos (AgendaId, TecnicoId)
SELECT a.AgendaId, t.TecnicoId
FROM OrdenesTrabajoTecnicos t
INNER JOIN Agendas a ON a.OrdenTrabajoId = t.OrdenTrabajoId;
");

        migrationBuilder.DropTable(
            name: "OrdenesTrabajoTecnicos");

        migrationBuilder.DropColumn(
            name: "Fecha",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "HoraFin",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "HoraInicio",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "FechaProgramada",
            table: "Levantamientos");

        migrationBuilder.DropColumn(
            name: "HoraFin",
            table: "Levantamientos");

        migrationBuilder.DropColumn(
            name: "HoraInicio",
            table: "Levantamientos");

        migrationBuilder.DropColumn(
            name: "TecnicoId",
            table: "Levantamientos");

        migrationBuilder.DropColumn(
            name: "TecnicoId",
            table: "Agendas");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agendas_OrdenesTrabajo_OrdenTrabajoId",
            table: "Agendas");

        migrationBuilder.DropForeignKey(
            name: "FK_Agendas_Solicitudes_SolicitudId",
            table: "Agendas");

        migrationBuilder.DropTable(
            name: "AgendasTecnicos");

        migrationBuilder.DropIndex(
            name: "IX_Agendas_OrdenTrabajoId",
            table: "Agendas");

        migrationBuilder.DropColumn(
            name: "ObservacionesCliente",
            table: "OrdenesTrabajo");

        migrationBuilder.DropColumn(
            name: "OrdenTrabajoId",
            table: "Agendas");

        migrationBuilder.AddColumn<DateTime>(
            name: "Fecha",
            table: "OrdenesTrabajo",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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

        migrationBuilder.AddColumn<DateTime>(
            name: "FechaProgramada",
            table: "Levantamientos",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<TimeOnly>(
            name: "HoraFin",
            table: "Levantamientos",
            type: "time",
            nullable: false,
            defaultValue: new TimeOnly(0, 0, 0));

        migrationBuilder.AddColumn<TimeOnly>(
            name: "HoraInicio",
            table: "Levantamientos",
            type: "time",
            nullable: false,
            defaultValue: new TimeOnly(0, 0, 0));

        migrationBuilder.AddColumn<string>(
            name: "TecnicoId",
            table: "Levantamientos",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "SolicitudId",
            table: "Agendas",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TecnicoId",
            table: "Agendas",
            type: "nvarchar(max)",
            nullable: true);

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

        migrationBuilder.CreateIndex(
            name: "IX_OrdenesTrabajoTecnicos_OrdenTrabajoId",
            table: "OrdenesTrabajoTecnicos",
            column: "OrdenTrabajoId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendas_Solicitudes_SolicitudId",
            table: "Agendas",
            column: "SolicitudId",
            principalTable: "Solicitudes",
            principalColumn: "SolicitudId",
            onDelete: ReferentialAction.Cascade);
    }
}
