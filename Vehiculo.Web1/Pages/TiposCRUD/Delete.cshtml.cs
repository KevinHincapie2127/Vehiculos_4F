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
    public class DeleteModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public DeleteModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Tipos Tipos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipos = await _context.Tipos.FirstOrDefaultAsync(m => m.Id == id);

            if (tipos is not null)
            {
                Tipos = tipos;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipos = await _context.Tipos.FindAsync(id);
            if (tipos != null)
            {
                Tipos = tipos;
                _context.Tipos.Remove(Tipos);

                _context.Auditorias.Add(new Auditoria
                {
                    Tabla = "Tipos",
                    Accion = "Eliminar",
                    Descripcion = $"Se eliminó el Tipo {Tipos.Nombre}",
                    Fecha = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
