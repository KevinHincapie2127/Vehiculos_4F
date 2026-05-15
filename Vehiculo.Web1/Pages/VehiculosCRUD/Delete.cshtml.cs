using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;


namespace ApiRazor.Vehiculo.Web1.KH.Pages.VehiculosCRUD
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Vehiculos Vehiculos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var vehiculo = await _context.Vehiculos.FirstOrDefaultAsync(m => m.Id == id);

            if (vehiculo == null)
                return NotFound();

            Vehiculos = vehiculo;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);

                _context.Auditorias.Add(
                    new Auditoria
                    {
                        Tabla = "Vehiculos",
                        Accion = "Eliminar",
                        Descripcion = $"Se eliminó el vehículo {vehiculo.Marca} {vehiculo.Modelo}"
                    }
                );

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}