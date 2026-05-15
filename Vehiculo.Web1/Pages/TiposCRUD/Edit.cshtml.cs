using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.TiposCRUD
{
    public class EditModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public EditModel(Lib_Vehiculo.Data.KH.AppDbContext context)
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

            var tipos =  await _context.Tipos.FirstOrDefaultAsync(m => m.Id == id);
            if (tipos == null)
            {
                return NotFound();
            }
            Tipos = tipos;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Tipos).State = EntityState.Modified;

            try
            {
                _context.Auditorias.Add(new Auditoria
                {
                    Tabla = "Tipo",
                    Accion = "Editar",
                    Descripcion = $"Se editó el tipo {Tipos.Nombre}",
                    Fecha = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TiposExists(Tipos.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool TiposExists(int id)
        {
            return _context.Tipos.Any(e => e.Id == id);
        }
    }
}
