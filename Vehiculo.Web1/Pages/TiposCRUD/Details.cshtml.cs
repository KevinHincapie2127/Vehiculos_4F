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
    public class DetailsModel : PageModel
    {
        private readonly Lib_Vehiculo.Data.KH.AppDbContext _context;

        public DetailsModel(Lib_Vehiculo.Data.KH.AppDbContext context)
        {
            _context = context;
        }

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
    }
}
