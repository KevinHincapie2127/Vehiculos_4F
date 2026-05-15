using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.VehiculosCRUD
{
    public class IndexModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public IndexModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

        public IList<Vehiculos> Vehiculos { get; set; } = default!;

        public async Task OnGetAsync()

        {
            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Vehiculos",
                Accion = "Acceso",
                Descripcion = "El usuario ingresó a la página Vehiculos",
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();

            Vehiculos = await _context.Vehiculos
          .Include(v => v.Tipo)
          .ToListAsync();
        }
    }
}
