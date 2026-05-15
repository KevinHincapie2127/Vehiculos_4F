using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Vehiculo.Data;
using Vehiculo.Domain.Entities;

namespace Vehiculo2.Web.Pages.Vehiculo
{
    public class EditModel : PageModel
    {
        private readonly Vehiculo.Data.AppDbContext _context;

        public EditModel(Vehiculo.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Vehiculos Vehiculos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculos =  await _context.Vehiculo.FirstOrDefaultAsync(m => m.Id == id);
            if (vehiculos == null)
            {
                return NotFound();
            }
            Vehiculos = vehiculos;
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

            _context.Attach(Vehiculos).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehiculosExists(Vehiculos.Id))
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

        private bool VehiculosExists(int id)
        {
            return _context.Vehiculo.Any(e => e.Id == id);
        }
    }
}
