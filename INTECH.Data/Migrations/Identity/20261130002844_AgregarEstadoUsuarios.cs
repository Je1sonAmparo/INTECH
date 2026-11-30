using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations.Identity;

/// <inheritdoc />
public partial class _20261130002844_AgregarEstadoUsuarios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "Inactivo",
            table: "AspNetUsers",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "AspNetUsers",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "MotivoInactivo",
            table: "AspNetUsers",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.UpdateData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "4d5d30d0-65b0-494d-a356-69a6a25e1063",
            columns: new[] { "Inactivo", "IsDeleted", "MotivoInactivo" },
            values: new object[] { false, false, "" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Inactivo",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "IsDeleted",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "MotivoInactivo",
            table: "AspNetUsers");
    }
}
