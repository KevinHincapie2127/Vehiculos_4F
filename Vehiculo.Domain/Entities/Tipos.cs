using System;
using System.Collections.Generic;
using System.Text;

namespace Lib_Vehiculo.Domain.KH.Entities
{
    public class Tipos
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Hibrido { get; set; }

        public ICollection<Vehiculos> Vehiculos { get; set; } = new List<Vehiculos>();


    }
}
