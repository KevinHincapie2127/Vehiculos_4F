using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lib_Vehiculo.Data.KH.Migrations
{
    /// <inheritdoc />
    public partial class Precio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Precio",
                table: "Vehiculos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Precio",
                table: "Vehiculos");
        }
    }
}
