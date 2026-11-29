using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Pages.PageReportes
{
    public class AlquilerXClienteModel : PageModel
    {
        private readonly Controladora unaControladora = new Controladora();

        public List<Cliente> Clientes { get; private set; } = new List<Cliente>();

        public List<Contratacion> Alquileres { get; private set; }
            = new List<Contratacion>();

        [BindProperty]
        public int? IdCliente { get; set; }

        public decimal TotalCliente { get; private set; }

        public void OnGet()
        {
            Clientes = unaControladora.ListarClientes();
        }

        public IActionResult OnPostListar()
        {
            Clientes = unaControladora.ListarClientes();

            if (IdCliente.GetValueOrDefault() <= 0)
            {
                ModelState.AddModelError(nameof(IdCliente), "Seleccioná un cliente.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (Contratacion unAlquiler in unaControladora.ListarContrataciones())
            {
                if (unAlquiler.Cliente?.Id == IdCliente)
                {
                    Alquileres.Add(unAlquiler);
                    TotalCliente += Convert.ToDecimal(unAlquiler.Total);
                }
            }

            return Page();
        }
    }
}
