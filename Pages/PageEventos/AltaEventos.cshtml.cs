using System;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;
using EventoTipo = Obligatorio.Dominio.Enums.TipoEvento.TipoEventoEnum;

namespace Obligatorio.Pages.Eventos
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public int id { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            id = unaControladora.ProximoIdEvento();
        }

        public IActionResult OnPostAgregar()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdEvento();

                string nombre = Request.Form["nombre"].ToString().Trim();
                string ubicacion = Request.Form["Ubicacion"].ToString().Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    throw new Exception("Debe ingresar el nombre del evento.");
                }

                if (!DateTime.TryParseExact(
                    Request.Form["fecha"].ToString(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fecha))
                {
                    throw new Exception("Debe ingresar una fecha válida.");
                }

                if (!int.TryParse(Request.Form["tipo"].ToString(), out int valorTipo)
                    || !Enum.IsDefined(typeof(EventoTipo), valorTipo)
                    || valorTipo == (int)EventoTipo.SeleccionarUnTipo)
                {
                    Mensaje = "Debe seleccionar un tipo de evento válido.";
                    return Page();
                }

                EventoTipo tipoEvento = (EventoTipo)valorTipo;

                if (string.IsNullOrWhiteSpace(ubicacion))
                {
                    throw new Exception("Debe ingresar la ubicación del evento.");
                }

                if (!TimeSpan.TryParse(
                    Request.Form["HoraInicio"].ToString(),
                    CultureInfo.InvariantCulture,
                    out TimeSpan horaInicio)
                    || horaInicio < TimeSpan.Zero
                    || horaInicio >= TimeSpan.FromDays(1))
                {
                    throw new Exception("Debe ingresar una hora de inicio válida.");
                }

                if (!TimeSpan.TryParse(
                    Request.Form["HoraFin"].ToString(),
                    CultureInfo.InvariantCulture,
                    out TimeSpan horaFin)
                    || horaFin < TimeSpan.Zero
                    || horaFin >= TimeSpan.FromDays(1))
                {
                    throw new Exception("Debe ingresar una hora de fin válida.");
                }

                if (!int.TryParse(
                    Request.Form["CantAsistentes"].ToString(),
                    out int cantAsistentes)
                    || cantAsistentes < 0)
                {
                    throw new Exception("Debe ingresar una cantidad de asistentes válida.");
                }

                Evento unEvento = new Evento(
                    id,
                    nombre,
                    fecha,
                    tipoEvento,
                    ubicacion,
                    horaInicio,
                    horaFin,
                    cantAsistentes);

                if (!unaControladora.AltaEvento(unEvento))
                {
                    Mensaje = "No se pudo guardar el evento.";
                    return Page();
                }

                return RedirectToPage("./ListarEventos");
            }
            catch (Exception error)
            {
                Mensaje = error.Message;
                return Page();
            }
        }
    }
}