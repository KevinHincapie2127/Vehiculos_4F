using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vehiculo.Data;
using Vehiculo.Domain.Entities;

namespace Vehiculo2.Web.Pages.Vehiculo
{
    public class DetailsModel : PageModel
    {
        private readonly Vehiculo.Data.AppDbContext _context;

        public DetailsModel(Vehiculo.Data.AppDbContext context)
        {
            _context = context;
        }

        public Vehiculos Vehiculos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculos = await _context.Vehiculo.FirstOrDefaultAsync(m => m.Id == id);

            if (vehiculos is not null)
            {
                Vehiculos = vehiculos;

                return Page();
            }

            return NotFound();
        }
    }
}
