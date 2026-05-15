using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.TiposCRUD
{
    public class IndexModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public IndexModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

        public IList<Tipos> Tipo { get; set; } = new List<Tipos>();

        public async Task OnGetAsync()
        {
            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Tipos",
                Accion = "Acceso",
                Descripcion = "El usuario ingresó a la lista de tipos",
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();

            Tipo = await _context.Tipos.ToListAsync();
        }
    }
}