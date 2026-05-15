using System;
using System.Collections.Generic;
using System.Text;

namespace Lib_Vehiculo.Domain.KH.Entities
{
    public class Vehiculos
    {
        public int Id { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public string Color { get; set; }

        public decimal Precio { get; set; }

        public decimal Descuento { get; set; }
        public decimal PrecioFinal { get; set; }

        public DateTime FechaIngreso { get; set; }
        public bool Vendido { get; set; }

        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }

        public int TipoId { get; set; }
        public Tipos? Tipo { get; set; }
    }

}
