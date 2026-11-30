using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;
using Obligatorio.Dominio.Enums;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

namespace Obligatorio.Pages.Clientes
{
    public class ModificarModel : PageModel
    {
        public Cliente cliente { get; set; }
        public string Mensaje { get; set; } = "";
        public IActionResult OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            cliente = unaControladora.BuscarCliente(id);

            if (cliente == null)
            {
                return NotFound($"No se encontró el cliente con ID {id}.");
            }

            return Page();
        }
        public IActionResult OnPostModificar()
        {
            var formulario = Request.Form;

            if (!int.TryParse(formulario["id"].ToString(), out int id) || id <= 0)
            {
                return BadRequest("El ID del cliente no es válido.");
            }

            Controladora unaControladora = new Controladora();
            cliente = unaControladora.BuscarCliente(id);

            if (cliente == null)
            {
                return NotFound($"No se encontró el cliente con ID {id}.");
            }

            try
            {
                string nombre = formulario["nombre"].ToString().Trim();
                string direccion = formulario["direccion"].ToString().Trim();
                string telefono = formulario["telefono"].ToString().Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                    throw new Exception("Debe ingresar el nombre del cliente.");

                if (string.IsNullOrWhiteSpace(direccion))
                    throw new Exception("Debe ingresar la dirección del cliente.");

                if (string.IsNullOrWhiteSpace(telefono))
                    throw new Exception("Debe ingresar el teléfono del cliente.");

                string tipoIngresado = formulario["tipo"].ToString();

                if (!Enum.TryParse(tipoIngresado, out TipoCliente tipo)
                    || (tipo != TipoCliente.Empresa
                        && tipo != TipoCliente.Particular
                        && tipo != TipoCliente.Organizaciones))
                {
                    throw new Exception("Debe seleccionar un tipo de cliente.");
                }

                string documento = formulario["documento"].ToString();
                string email = formulario["email"].ToString();

                string valorActivo = formulario["activo"][0] ?? "";
                bool activo = valorActivo == "on"
                    || (bool.TryParse(valorActivo, out bool valor) && valor);

                unaControladora.ModificarCliente(
                    id, tipo, nombre, documento, telefono, email, direccion, activo);

                return RedirectToPage("./Listar");
            }
            catch (Exception error)
            {
                Mensaje = error.Message;
                return Page();
            }
        }
    }
}