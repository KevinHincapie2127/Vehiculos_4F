using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.Auditorias
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Auditoria> Auditorias { get; set; }

        public async Task OnGetAsync()
        {
            Auditorias = await _context.Auditorias
                .OrderByDescending(a => a.Fecha)
                .ToListAsync();
        }
    }
}