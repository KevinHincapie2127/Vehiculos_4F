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
    public class IndexModel : PageModel
    {
        private readonly Vehiculo.Data.AppDbContext _context;

        public IndexModel(Vehiculo.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Vehiculos> Vehiculos { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Vehiculos = await _context.Vehiculo.ToListAsync();
        }
    }
}
