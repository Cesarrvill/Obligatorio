using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;
using EquipamientoEntidad = Obligatorio.Dominio.Entidades.Equipamiento;

namespace Obligatorio.Pages.PageReportes
{
    public class AlquilerXEquipamientoModel : PageModel
    {
        private readonly Controladora unaControladora = new Controladora();

        public List<EquipamientoEntidad> Equipamientos { get; private set; } = new List<EquipamientoEntidad>();

        public List<Contratacion> Alquileres { get; private set; }
            = new List<Contratacion>();

        [BindProperty]
        public int? IdEquipamiento { get; set; }

        public int CantidadEquipos { get; private set; }

        public decimal TotalEquipamiento { get; private set; }

        public void OnGet()
        {
            Equipamientos = unaControladora.ListarEquipamientos();
        }

        public IActionResult OnPostListar()
        {
            Equipamientos = unaControladora.ListarEquipamientos();

            if (IdEquipamiento.GetValueOrDefault() <= 0)
            {
                ModelState.AddModelError(
                    nameof(IdEquipamiento), "Seleccioná un equipamiento.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (Contratacion unAlquiler in unaControladora.ListarContrataciones())
            {
                Contratacion? detalle = unaControladora.BuscarContratacion(unAlquiler.Id);
                var lineas = detalle?.LineasContratacion;

                if (lineas == null)
                {
                    continue;
                }

                bool contieneEquipamiento = false;

                foreach (LineaContratacion unaLinea in lineas)
                {
                    if (unaLinea.Equipamiento?.Id == IdEquipamiento)
                    {
                        contieneEquipamiento = true;
                        CantidadEquipos += unaLinea.Cantidad;
                        TotalEquipamiento += Convert.ToDecimal(unaLinea.SubTotal);
                    }
                }

                if (contieneEquipamiento)
                {
                    Alquileres.Add(unAlquiler);
                }
            }

            return Page();
        }
    }
}