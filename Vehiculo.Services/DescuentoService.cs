using Lib_Vehiculo.Domain.KH.Entities;

namespace Lib_Vehiculo.Services.KH
{
    public class DescuentoService
    {
        public decimal CalcularDescuento(List<Vehiculos> vehiculosPersona, Vehiculos nuevo)
        {
            decimal descuento = 0m;

            int añoActual = DateTime.Now.Year;

            if (vehiculosPersona.Count >= 2)
                descuento += 0.105m;

            var finDeAño = new DateTime(añoActual, 12, 31);
            var diasRestantes = (finDeAño - DateTime.Now).Days;

            bool fechaCercanaFinDeAño = diasRestantes <= 60;
            bool coleccionActual = nuevo.Año == añoActual;

            if (fechaCercanaFinDeAño && coleccionActual)
                descuento += 0.10m;

            bool masDeUnaColeccionSinVender = nuevo.Año < añoActual - 1;

            if (masDeUnaColeccionSinVender)
                descuento += 0.17m;

            if (descuento > 0.50m)
                descuento = 0.50m;

            return descuento;
        }

        public decimal CalcularPrecioFinal(decimal precio, decimal descuento)
        {
            return precio - (precio * descuento);
        }
    }
}
