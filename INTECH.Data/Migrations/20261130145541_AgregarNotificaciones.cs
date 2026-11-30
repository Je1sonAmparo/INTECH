using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations;

/// <inheritdoc />
public partial class _20261130145541_AgregarNotificaciones : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Notificaciones",
            columns: table => new
            {
                NotificacionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Mensaje = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Leida = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notificaciones", x => x.NotificacionId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Notificaciones");
    }
}
