using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vehiculo.Data;
using Vehiculo.Domain.Entities;

namespace Vehiculo2.Web.Pages.Vehiculo
{
    public class CreateModel : PageModel
    {
        private readonly Vehiculo.Data.AppDbContext _context;

        public CreateModel(Vehiculo.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Vehiculos Vehiculos { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Vehiculo.Add(Vehiculos);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
