using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;
using Equipo = Obligatorio.Dominio.Entidades.Equipamiento;

namespace Obligatorio.Pages.Contrataciones
{
    public class ModificarContratacionModel : PageModel
    {
        private readonly Controladora unaControladora = new Controladora();

        public Contratacion Contratacion { get; private set; } = null!;
        public List<Equipo> Equipamientos { get; private set; } = new List<Equipo>();
        public string Mensaje { get; private set; } = "";

        public IActionResult OnGet(int id)
        {
            return CargarPagina(id);
        }

        public IActionResult OnPostModificar(
            int id, int idLinea, int idEquipamiento, int cantidad, string? saldoPendiente)
        {
            string saldoIngresado = (saldoPendiente ?? "").Trim().Replace(',', '.');

            if (idLinea <= 0 || idEquipamiento <= 0 || cantidad <= 0
                || !decimal.TryParse(saldoIngresado, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal saldo)
                || saldo != decimal.Round(saldo, 2))
            {
                Mensaje = "Ingresá un equipo, una cantidad mayor que cero y un saldo válido.";
                return CargarPagina(id);
            }

            try
            {
                unaControladora.ModificarLineaContratacion(
                    id, idLinea, idEquipamiento, cantidad, saldo);

                return RedirectToPage("./ModificarContratacion", new { id });
            }
            catch (Exception error) when (error.InnerException is SqlException)
            {
                var errorSql = (SqlException)error.InnerException!;
                Mensaje = errorSql.Number >= 50001 && errorSql.Number <= 50005
                    ? errorSql.Message
                    : "No se pudo guardar la línea.";

                return CargarPagina(id);
            }
        }

        private IActionResult CargarPagina(int id)
        {
            var contratacion = unaControladora.BuscarContratacion(id);

            if (contratacion == null)
            {
                return NotFound();
            }

            Contratacion = contratacion;
            Equipamientos = unaControladora.ListarEquipamientos();
            return Page();
        }
    }
}