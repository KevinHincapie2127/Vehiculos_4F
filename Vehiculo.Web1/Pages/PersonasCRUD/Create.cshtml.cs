using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.PersonasCRUD
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Persona Persona { get; set; } = new Persona();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Personas.Add(Persona);

            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Personas",
                Accion = "Crear",
                Descripcion = $"Se creó la persona {Persona.Nombre}",
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}