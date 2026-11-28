
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using EntidadEquipamiento = Obligatorio.Dominio.Entidades.Equipamiento;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Pages.Contrataciones
{
    public class AltaModel : PageModel
    {
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<Evento> Eventos { get; set; } = new List<Evento>();
        public List<EntidadEquipamiento> Equipamientos { get; set; } = new List<EntidadEquipamiento>();
        public List<LineaContratacion> LineaContratacion { get; set; } = new List<LineaContratacion>();

        public string Mensaje { get; set; } = "";
        public int idLinea { get; set; }
        public decimal Precio { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }

        [BindProperty]
        public DatosContratacion Contratacion { get; set; } =
            new DatosContratacion();

        [BindProperty] public int? idCliente { get; set; }
        [BindProperty] public int? idEvento { get; set; }
        [BindProperty] public int? idEquipamiento { get; set; }
        [BindProperty] public int? Cantidad { get; set; }
        [BindProperty] public string? SaldoPendiente { get; set; }

        public void OnGet()
        {
            Contratacion.Fecha = DateTime.Today;
            Contratacion.FechaInicio = DateTime.Today;
            Contratacion.FechaFin = DateTime.Today;

            CargarDatos();
        }

        public IActionResult OnPostCargarPrecio()
        {
            CargarDatos();
            return Page();
        }

        public IActionResult OnPostCalcularSubTotal()
        {
            CargarDatos();
            return Page();
        }

        public IActionResult OnPostAgregarLinea()
        {
            CargarDatos();

            EntidadEquipamiento? unEquipamiento = Equipamientos.FirstOrDefault(equipo => equipo.Id == idEquipamiento);

            if (unEquipamiento == null)
            {
                Mensaje = "Debe seleccionar un equipamiento.";
                return Page();
            }

            if (!Cantidad.HasValue || Cantidad.Value <= 0)
            {
                Mensaje = "La cantidad debe ser mayor que cero.";
                return Page();
            }

            int cantidadAgregada = LineaContratacion
                .Where(linea => linea.Equipamiento.Id == unEquipamiento.Id)
                .Sum(linea => linea.Cantidad);

            if (Cantidad.Value > unEquipamiento.CantidadDisponible - cantidadAgregada)
            {
                Mensaje = "No hay suficiente cantidad disponible.";
                return Page();
            }

            decimal saldo = 0;

            if (!string.IsNullOrWhiteSpace(SaldoPendiente)
                && !decimal.TryParse(
                    SaldoPendiente,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out saldo))
            {
                Mensaje = "Debe ingresar un saldo pendiente válido.";
                return Page();
            }

            if (saldo < 0 || saldo > SubTotal)
            {
                Mensaje = "El saldo pendiente debe estar entre cero y el subtotal.";
                return Page();
            }

            LineaContratacion nuevaLinea = new LineaContratacion(
                idLinea, unEquipamiento, Cantidad.Value, SubTotal, saldo);

            Controladora unaControladora = new Controladora();
            unaControladora.AltaLineaContratacion(nuevaLinea);

            idEquipamiento = null;
            Cantidad = null;
            SaldoPendiente = null;

            ModelState.Remove(nameof(idEquipamiento));
            ModelState.Remove(nameof(Cantidad));
            ModelState.Remove(nameof(SaldoPendiente));

            CargarDatos();
            return Page();
        }

        public IActionResult OnPostAgregarContratacion()
        {
            CargarDatos();

            if (!Contratacion.Fecha.HasValue
                || !Contratacion.FechaInicio.HasValue
                || !Contratacion.FechaFin.HasValue)
            {
                Mensaje = "Debe ingresar las tres fechas de la contratación.";
                return Page();
            }

            if (Contratacion.FechaFin.Value < Contratacion.FechaInicio.Value)
            {
                Mensaje = "La fecha de fin no puede ser anterior a la de inicio.";
                return Page();
            }

            Cliente? unCliente = Clientes.FirstOrDefault(
                cliente => cliente.Id == idCliente);

            Evento? unEvento = Eventos.FirstOrDefault(
                evento => evento.Id == idEvento);

            if (unCliente == null || unEvento == null)
            {
                Mensaje = "Debe seleccionar un cliente y un evento.";
                return Page();
            }

            if (LineaContratacion.Count == 0)
            {
                Mensaje = "Debe agregar al menos una línea.";
                return Page();
            }

            Contratacion unaContratacion = new Contratacion(
                0,
                Contratacion.Fecha.Value,
                Contratacion.FechaInicio.Value,
                Contratacion.FechaFin.Value,
                unCliente,
                unEvento,
                new List<LineaContratacion>(LineaContratacion),
                Total);

            try
            {
                Controladora unaControladora = new Controladora();

                if (!unaControladora.AltaContratacion(unaContratacion))
                {
                    Mensaje = "Error al guardar la contratación.";
                    return Page();
                }

                return RedirectToPage("./ListarContrataciones");
            }
            catch (Exception error)
            {
                Mensaje = error.Message;
                return Page();
            }
        }

        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();

            Clientes = unaControladora.ListarClientes().ToList();
            Eventos = unaControladora.ListarEventos().ToList();
            Equipamientos = unaControladora.ListarEquipamientos().ToList();
            LineaContratacion = unaControladora.ListarLineasContratacion().ToList();

            Contratacion.Id = 0;
            idLinea = LineaContratacion.Count == 0
                ? 1
                : LineaContratacion.Max(linea => linea.Id) + 1;

            Total = LineaContratacion.Sum(linea => linea.SubTotal);

            EntidadEquipamiento? unEquipamiento = Equipamientos.FirstOrDefault(equipo => equipo.Id == idEquipamiento);

            Precio = unEquipamiento?.PrecioAlquiler ?? 0;
            SubTotal = Precio * (Cantidad ?? 0);
        }

        public class DatosContratacion
        {
            public int Id { get; set; }
            public DateTime? Fecha { get; set; }
            public DateTime? FechaInicio { get; set; }
            public DateTime? FechaFin { get; set; }
        }
    }
}
