using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INTECH.Migrations.Identity;

/// <inheritdoc />
public partial class _20261130195536_CambiarContrasenaAdmin : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "4d5d30d0-65b0-494d-a356-69a6a25e1063",
            column: "PasswordHash",
            value: "AQAAAAIAAYagAAAAEPC/oDD8+qpA7qWoq+Flyxn/R8DcP4CFGo6RIaFm/ovcbP7+vatTyM1mOAHRvHBKZw==");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "4d5d30d0-65b0-494d-a356-69a6a25e1063",
            column: "PasswordHash",
            value: "AQAAAAIAAYagAAAAEBpUpJtjUT1J1rgHrNB5JRV0pCR+d9CxHDy5PJwCrBvWmMECBG1HjjC2P1Jk5Rk9Qw==");
    }
}
