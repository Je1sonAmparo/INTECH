using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261129213239_RehacerHistorialCambios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HistorialesDetalle");

        migrationBuilder.DropColumn(
            name: "IsDeleted",
            table: "Historiales");

        migrationBuilder.DropColumn(
            name: "TecnicoId",
            table: "Historiales");

        migrationBuilder.RenameColumn(
            name: "FechaFinalizacion",
            table: "Historiales",
            newName: "Fecha");

        migrationBuilder.AddColumn<string>(
            name: "Descripcion",
            table: "Historiales",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "EstadoSolicitudId",
            table: "Historiales",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "UsuarioId",
            table: "Historiales",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_Historiales_EstadoSolicitudId",
            table: "Historiales",
            column: "EstadoSolicitudId");

        migrationBuilder.AddForeignKey(
            name: "FK_Historiales_EstadosSolicitudes_EstadoSolicitudId",
            table: "Historiales",
            column: "EstadoSolicitudId",
            principalTable: "EstadosSolicitudes",
            principalColumn: "EstadoSolicitudId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Historiales_EstadosSolicitudes_EstadoSolicitudId",
            table: "Historiales");

        migrationBuilder.DropIndex(
            name: "IX_Historiales_EstadoSolicitudId",
            table: "Historiales");

        migrationBuilder.DropColumn(
            name: "Descripcion",
            table: "Historiales");

        migrationBuilder.DropColumn(
            name: "EstadoSolicitudId",
            table: "Historiales");

        migrationBuilder.DropColumn(
            name: "UsuarioId",
            table: "Historiales");

        migrationBuilder.RenameColumn(
            name: "Fecha",
            table: "Historiales",
            newName: "FechaFinalizacion");

        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "Historiales",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "TecnicoId",
            table: "Historiales",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "HistorialesDetalle",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                HistorialId = table.Column<int>(type: "int", nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HistorialesDetalle", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_HistorialesDetalle_Historiales_HistorialId",
                    column: x => x.HistorialId,
                    principalTable: "Historiales",
                    principalColumn: "HistorialId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_HistorialesDetalle_HistorialId",
            table: "HistorialesDetalle",
            column: "HistorialId");
    }
}
