using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261203233253_AgregarCancelacionVisitas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "Cancelada",
            table: "Agendas",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "MotivoCancelacion",
            table: "Agendas",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: false,
            defaultValue: "");

        migrationBuilder.InsertData(
            table: "EstadosSolicitudes",
            columns: new[] { "EstadoSolicitudId", "Nombre" },
            values: new object[] { 11, "Visita cancelada" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "EstadosSolicitudes",
            keyColumn: "EstadoSolicitudId",
            keyValue: 11);

        migrationBuilder.DropColumn(
            name: "Cancelada",
            table: "Agendas");

        migrationBuilder.DropColumn(
            name: "MotivoCancelacion",
            table: "Agendas");
    }
}
