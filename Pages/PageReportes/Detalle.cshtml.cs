using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Pages.PageReportes
{
    public class DetalleModel : PageModel
    {
        private readonly Controladora unaControladora = new Controladora();

        public Contratacion? Alquiler { get; private set; }

        public string PaginaVolver { get; private set; } = "./AlquilerXCliente";

        public IActionResult OnGet(int id, string? origen)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            Alquiler = unaControladora.BuscarContratacion(id);

            if (Alquiler == null)
            {
                return NotFound();
            }

            if (origen == "fecha")
            {
                PaginaVolver = "./AlquilerXFecha";
            }
            else if (origen == "equipamiento")
            {
                PaginaVolver = "./AlquilerXEquipamiento";
            }

            return Page();
        }
    }
}