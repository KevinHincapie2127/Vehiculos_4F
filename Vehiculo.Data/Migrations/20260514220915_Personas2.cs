using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lib_Vehiculo.Data.KH.Migrations
{
    /// <inheritdoc />
    public partial class Personas2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "Vehiculos");

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioFinal",
                table: "Vehiculos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrecioFinal",
                table: "Vehiculos");

            migrationBuilder.AddColumn<int>(
                name: "ClienteId",
                table: "Vehiculos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
