using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lib_Vehiculo.Data.KH;
using Lib_Vehiculo.Domain.KH.Entities;
using Lib_Vehiculo.Services.KH;

namespace ApiRazor.Vehiculo.Web1.KH.Pages.VehiculosCRUD
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly DescuentoService _descuentoService;

        public CreateModel(AppDbContext context, DescuentoService descuentoService)
        {
            _context = context;
            _descuentoService = descuentoService;
        }

        [BindProperty]
        public Vehiculos Vehiculos { get; set; } = default!;

        public decimal? DescuentoCalculado { get; set; }
        public decimal? PrecioFinalCalculado { get; set; }

        public IActionResult OnGet()
        {
            CargarListas();
            return Page();
        }

        public IActionResult OnPostCalcular()
        {
            ModelState.Remove("Vehiculos.Persona");
            ModelState.Remove("Vehiculos.Tipo");

            CargarListas();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var vehiculosPersona = _context.Vehiculos
                .Where(v => v.PersonaId == Vehiculos.PersonaId)
                .ToList();

            var descuento = _descuentoService.CalcularDescuento(vehiculosPersona, Vehiculos);

            DescuentoCalculado = descuento;
            PrecioFinalCalculado = _descuentoService.CalcularPrecioFinal(Vehiculos.Precio, descuento);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Vehiculos.Persona");
            ModelState.Remove("Vehiculos.Tipo");

            if (!ModelState.IsValid)
            {
                CargarListas();
                return Page();
            }

            var vehiculosPersona = _context.Vehiculos
                .Where(v => v.PersonaId == Vehiculos.PersonaId)
                .ToList();

            var descuento = _descuentoService.CalcularDescuento(vehiculosPersona, Vehiculos);

            Vehiculos.Descuento = descuento;
            Vehiculos.PrecioFinal = _descuentoService.CalcularPrecioFinal(Vehiculos.Precio, descuento);
            Vehiculos.FechaIngreso = DateTime.Now;
            Vehiculos.Vendido = false;

            _context.Vehiculos.Add(Vehiculos);

            _context.Auditorias.Add(new Auditoria
            {
                Tabla = "Vehiculos",
                Accion = "Crear",
                Descripcion = $"Vehículo creado: {Vehiculos.Marca} {Vehiculos.Modelo} | Descuento: {descuento:P1}",
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }


        private void CargarListas()
        {
            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nombre");
            ViewData["PersonaId"] = new SelectList(_context.Set<Persona>(), "Id", "Nombre");
        }
    }
}
