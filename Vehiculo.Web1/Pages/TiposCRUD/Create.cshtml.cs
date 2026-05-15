using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.TiposCRUD
{
    public class CreateModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public CreateModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Tipos Tipo { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                return Page();
            }

            _context.Tipos.Add(Tipo);
            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Tipo",
                Accion = "Crear",
                Descripcion = $"Se creó el Tipo {Tipo.Nombre}",
                Fecha = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
