
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Pages.Contrataciones
{
    public class EliminarModel : PageModel
    {
        public Contratacion contratacion { get; set; } = null!;

        public IActionResult OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            var unaContratacion = unaControladora.BuscarContratacion(id);

            if (unaContratacion == null)
            {
                return NotFound();
            }

            contratacion = unaContratacion;
            return Page();
        }

        public IActionResult OnPostEliminar(int id)
        {
            Controladora unaControladora = new Controladora();
            unaControladora.BajaContratacion(id);

            return RedirectToPage("./ListarContrataciones");
        }
    }
}