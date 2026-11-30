using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AureaApi.Migrations
{
    /// <inheritdoc />
    public partial class ModelosActualizados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [Pedidos]) THROW 50000, 'Hay pedidos existentes: revisa sus estados antes de aplicar esta migracion.', 1;");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Pedidos");

            migrationBuilder.RenameColumn(
                name: "NumExterior",
                table: "Direcciones",
                newName: "NumeroExterior");

            migrationBuilder.RenameColumn(
                name: "NumInterior",
                table: "Direcciones",
                newName: "NumeroInterior");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha",
                table: "Pedidos",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroExterior",
                table: "Direcciones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaActualizacion",
                table: "Carritos",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [Pedidos]) THROW 50000, 'Hay pedidos existentes: no se puede restaurar el estado booleano automaticamente.', 1;");
            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [Direcciones] WHERE TRY_CONVERT(int, [NumeroExterior]) IS NULL) THROW 50000, 'Hay numeros exteriores no numericos: no se puede restaurar el tipo int.', 1;");

            migrationBuilder.AlterColumn<int>(
                name: "NumeroExterior",
                table: "Direcciones",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.RenameColumn(
                name: "NumeroExterior",
                table: "Direcciones",
                newName: "NumExterior");

            migrationBuilder.RenameColumn(
                name: "NumeroInterior",
                table: "Direcciones",
                newName: "NumInterior");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fecha",
                table: "Pedidos",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "Estado",
                table: "Pedidos",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Pedidos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FechaActualizacion",
                table: "Carritos",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
