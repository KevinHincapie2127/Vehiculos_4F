using Microsoft.AspNetCore.Mvc.RazorPages;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Home",
                Accion = "Acceso",
                Descripcion = "Ingreso a la página principal",
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }
    }
}