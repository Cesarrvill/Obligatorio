using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Pages.PageReportes
{
    public class AlquilerXFechaModel : PageModel
    {
        private readonly Controladora unaControladora = new Controladora();

        public List<Contratacion> Alquileres { get; private set; }
            = new List<Contratacion>();

        [BindProperty]
        public DateTime? FechaDesde { get; set; }

        [BindProperty]
        public DateTime? FechaHasta { get; set; }

        public decimal TotalAlquilado { get; private set; }

        public void OnGet()
        {
            FechaDesde = DateTime.Today.AddDays(-7);
            FechaHasta = DateTime.Today;
        }

        public IActionResult OnPostListar()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!FechaDesde.HasValue || !FechaHasta.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Completá las dos fechas.");
                return Page();
            }

            DateTime desde = FechaDesde.Value.Date;
            DateTime hasta = FechaHasta.Value.Date;

            if (desde > hasta)
            {
                ModelState.AddModelError(
                    string.Empty, "La fecha desde debe ser anterior o igual a la fecha hasta.");
                return Page();
            }

            foreach (Contratacion unAlquiler in unaControladora.ListarContrataciones())
            {
                DateTime fecha = unAlquiler.Fecha.Date;

                if (fecha >= desde && fecha <= hasta)
                {
                    Alquileres.Add(unAlquiler);
                    TotalAlquilado += Convert.ToDecimal(unAlquiler.Total);
                }
            }

            return Page();
        }
    }
}