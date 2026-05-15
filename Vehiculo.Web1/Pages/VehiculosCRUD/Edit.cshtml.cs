using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;


namespace ApiRazor.Vehiculo.Web1.KH.Pages.VehiculosCRUD
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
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

            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nombre");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nombre");
                return Page();
            }

            _context.Attach(Vehiculos).State = EntityState.Modified;

            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Vehiculos",
                Accion = "Editar",
                Descripcion = $"Se editó el vehículo ID {Vehiculos.Id} - {Vehiculos.Marca} {Vehiculos.Modelo}",
                Fecha = DateTime.Now
            });

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehiculosExists(Vehiculos.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }

        private bool VehiculosExists(int id)
        {
            return _context.Vehiculos.Any(e => e.Id == id);
        }
    }
}