using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.PersonasCRUD
{
    public class DetailsModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public DetailsModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

        public Persona Persona { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var persona = await _context.Personas.FirstOrDefaultAsync(m => m.Id == id);

            if (persona is not null)
            {
                Persona = persona;

                return Page();
            }

            return NotFound();
        }
    }
}
