using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Enums;
using System.Security.Cryptography;
using EventoTipo = Obligatorio.Dominio.Enums.TipoEvento.TipoEventoEnum;



namespace Obligatorio.Pages.PageEventos
{
    public class ModificarEventoModel : PageModel
    {
        public string Mensaje { get; set; }
        public Dominio.Entidades.Evento evento { get; set; }

        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            evento = unaControladora.BuscarEvento(id);
        }


        public IActionResult OnPostModificar()
        {
            try
            {
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID del Evento");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El ID del Evento debe ser un numero");
                }
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar el Nombre del Evento");
                }
                if (Request.Form["fecha"] == "")
                {
                    throw new Exception("Debe ingresar la Fecha del Evento");
                }
                if (Request.Form["tipoevento"] == "")
                {
                    throw new Exception("Debe ingresar las Características del Evento   ");
                }
                if (Request.Form["Ubicacion"] == "")
                {
                    throw new Exception("Debe ingresar la Ubicación del Evento");
                }
                if (Request.Form["horainicio"] == "")
                {
                    throw new Exception("Debe ingresar la Hora de Inicio del Evento");
                }
                if (Request.Form["horafin"] == "")
                {
                    throw new Exception("Debe ingresar la Hora de Fin del Evento");
                }
                if (Request.Form["cantasistentes"] == "")
                {
                    throw new Exception("Debe ingresar la Cantidad de Asistentes del Evento");
                }


                int Id = int.Parse(Request.Form["id"]);
                string Nombre = Request.Form["nombre"];
                DateTime Fecha = DateTime.Parse(Request.Form["fecha"]);
                EventoTipo Tipoevento = (EventoTipo)Enum.Parse(typeof(EventoTipo), Request.Form["tipoevento"]);
                string Ubicacion = Request.Form["ubicacion"];
                TimeSpan HoraInicio = TimeSpan.Parse(Request.Form["horainicio"]);
                TimeSpan HoraFin = TimeSpan.Parse(Request.Form["horafin"]);
                int CantAsistentes = int.Parse(Request.Form["cantasistentes"]);

                Controladora unaControladora = new Controladora();
                unaControladora.ModificarEvento( Id, Nombre, Fecha, Tipoevento, Ubicacion, HoraInicio, HoraFin, CantAsistentes);

                return Redirect("./ListarEventos");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}