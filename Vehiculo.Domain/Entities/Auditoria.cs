using System;
using System.Collections.Generic;
using System.Text;

namespace Lib_Vehiculo.Domain.KH.Entities
{
    public class Auditoria
    {
        public int Id { get; set; }

        public string? Tabla { get; set; }

        public string? Accion { get; set; }

        public string? Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }
}
