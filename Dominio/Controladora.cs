using System;
using System.Collections.Generic;
using Obligatorio.Dominio.Entidades;
using Obligatorio.Dominio.Enums;
using Obligatorio.Persistencia;
using EventoTipo = Obligatorio.Dominio.Enums.TipoEvento.TipoEventoEnum;

namespace Obligatorio.Dominio
{
    public class Controladora
    {
        private readonly PControladora Persistencia;

        private static List<Cliente> aListaClientes = new List<Cliente>();
        private static List<Evento> aListaEventos = new List<Evento>();
        private static List<Equipamiento> aListaEquipamientos = new List<Equipamiento>();
        private static readonly List<LineaContratacion> aListaLineasContratacion = new List<LineaContratacion>();

        public Controladora()
        {
            Persistencia = new PControladora();
        }

        #region Clientes

        public int ProximoIdCliente()
        {
            return Persistencia.ProximoClienteId();
        }

        public List<Cliente> ListarClientes()
        {
            aListaClientes = Persistencia.ListaClientes();
            return aListaClientes;
        }

        public Cliente BuscarCliente(int pId)
        {
            foreach (Cliente unCliente in aListaClientes)
            {
                if (unCliente.Id == pId)
                {
                    return unCliente;
                }
            }

            return null;
        }

        public bool AltaCliente(Cliente pCliente)
        {
            Cliente ComparoCliente = BuscarCliente(pCliente.Id);

            if (ComparoCliente == null && Persistencia.AltaCliente(pCliente))
            {
                aListaClientes.Add(pCliente);
                return true;
            }

            return false;
        }

        public bool BajaCliente(int pId)
        {
            Cliente ClienteAEliminar = BuscarCliente(pId);

            if (ClienteAEliminar != null && Persistencia.BajaCliente(pId))
            {
                aListaClientes.Remove(ClienteAEliminar);
                return true;
            }

            return false;
        }

        public bool ModificarCliente(
            int pId, TipoCliente pTipo, string pNombre, string pDocumento,
            string pTelefono, string pEmail, string pDireccion, bool pActivo)
        {
            Cliente ClienteAModificar = BuscarCliente(pId);

            if (ClienteAModificar == null)
            {
                return false;
            }

            ClienteAModificar.Tipo = pTipo;
            ClienteAModificar.Nombre = pNombre;
            ClienteAModificar.Documento = pDocumento;
            ClienteAModificar.Telefono = pTelefono;
            ClienteAModificar.Email = pEmail;
            ClienteAModificar.Direccion = pDireccion;
            ClienteAModificar.Activo = pActivo;

            PCliente persistencia = new PCliente();
            return persistencia.Modificar(ClienteAModificar);
        }

        #endregion

        #region Evento

        public int ProximoIdEvento()
        {
            return Persistencia.ProximoEventoId();
        }

        public List<Evento> ListarEventos()
        {
            aListaEventos = Persistencia.ListaEventos();
            return aListaEventos;
        }

        public Evento BuscarEvento(int pId)
        {
            foreach (Evento unEvento in aListaEventos)
            {
                if (unEvento.Id == pId)
                {
                    return unEvento;
                }
            }

            return null;
        }

        public bool AltaEvento(Evento pEvento)
        {
            Evento ComparoEvento = BuscarEvento(pEvento.Id);

            if (ComparoEvento == null && Persistencia.AltaEvento(pEvento))
            {
                aListaEventos.Add(pEvento);
                return true;
            }

            return false;
        }

        public bool BajaEvento(int pId)
        {
            Evento EventoAEliminar = BuscarEvento(pId);

            if (EventoAEliminar != null && Persistencia.BajaEvento(pId))
            {
                aListaEventos.Remove(EventoAEliminar);
                return true;
            }

            return false;
        }

        public bool ModificarEvento(
     int pId, string pNombre, DateTime pFecha, EventoTipo pTipoEvento,
     string pUbicacion, TimeSpan pHoraInicio, TimeSpan pHoraFin,
     int pCantAsistentes)
        {
            Evento EventoAModificar = BuscarEvento(pId);

            if (EventoAModificar == null)
            {
                return false;
            }

            EventoAModificar.TipoEvento = pTipoEvento;
            EventoAModificar.Nombre = pNombre;
            EventoAModificar.Fecha = pFecha;
            EventoAModificar.Ubicacion = pUbicacion;
            EventoAModificar.HoraInicio = pHoraInicio;
            EventoAModificar.HoraFin = pHoraFin;
            EventoAModificar.CantAsistentes = pCantAsistentes;

            return Persistencia.ModificarEvento(EventoAModificar);
        }

        #endregion

        #region Equipamiento

        public int ProximoIdEquipamiento()
        {
            return Persistencia.ProximoEquipamientoId();
        }

        public List<Equipamiento> ListarEquipamientos()
        {
            aListaEquipamientos = Persistencia.ListaEquipamientos();
            return aListaEquipamientos;
        }

        public Equipamiento BuscarEquipamiento(int pId)
        {
            foreach (Equipamiento unEquipamiento in aListaEquipamientos)
            {
                if (unEquipamiento.Id == pId)
                {
                    return unEquipamiento;
                }
            }

            return null;
        }

        public bool AltaEquipamiento(Equipamiento pEquipamiento)
        {
            Equipamiento ComparoEquipamiento = BuscarEquipamiento(pEquipamiento.Id);

            if (ComparoEquipamiento == null
                && Persistencia.AltaEquipamiento(pEquipamiento))
            {
                aListaEquipamientos.Add(pEquipamiento);
                return true;
            }

            return false;
        }

        public bool BajaEquipamiento(int pId)
        {
            Equipamiento EquipamientoAEliminar = BuscarEquipamiento(pId);

            if (EquipamientoAEliminar != null
                && Persistencia.BajaEquipamiento(pId))
            {
                aListaEquipamientos.Remove(EquipamientoAEliminar);
                return true;
            }

            return false;
        }

        public bool ModificarEquipamiento(
            int pId, string pNombre, string pDescripcion, string pCaracteristicas,
            TipoEquipamiento.TipoEquipamento pTipo, int pCantidadDisponible,
            decimal pPrecioAlquiler)
        {
            Equipamiento EquipamientoAModificar = BuscarEquipamiento(pId);

            if (EquipamientoAModificar == null)
            {
                return false;
            }

            EquipamientoAModificar.Nombre = pNombre;
            EquipamientoAModificar.Descripcion = pDescripcion;
            EquipamientoAModificar.Caracteristicas = pCaracteristicas;
            EquipamientoAModificar.Tipo = pTipo;
            EquipamientoAModificar.CantidadDisponible = pCantidadDisponible;
            EquipamientoAModificar.PrecioAlquiler = pPrecioAlquiler;

            return Persistencia.ModificarEquipamiento(EquipamientoAModificar);
        }

        #endregion

        #region Contratacion

        public int ProximoIdContratacion()
        {
            return Persistencia.ProximoContratacionId();
        }

        public List<Contratacion> ListarContrataciones()
        {
            ListarClientes();
            ListarEventos();
            ListarEquipamientos();

            return Persistencia.ListaContrataciones();
        }

        public Contratacion? BuscarContratacion(int pId)
        {
            foreach (Contratacion unaContratacion in ListarContrataciones())
            {
                if (unaContratacion.Id == pId)
                {
                    return unaContratacion;
                }
            }

            return null;
        }

        public List<LineaContratacion> ListarLineasContratacion()
        {
            return new List<LineaContratacion>(aListaLineasContratacion);
        }

        public bool AltaLineaContratacion(LineaContratacion pLineaContratacion)
        {
            aListaLineasContratacion.Add(pLineaContratacion);
            return true;
        }

        public void LimpiarLineasContratacion()
        {
            aListaLineasContratacion.Clear();
        }

        public bool AltaContratacion(Contratacion pContratacion)
        {
            if (Persistencia.AltaContratacion(pContratacion))
            {
                LimpiarLineasContratacion();
                return true;
            }

            return false;
        }
        public bool ModificarLineaContratacion(int idContratacion, int idLinea, int idEquipamiento, int cantidad, decimal saldo)
        {
            return Persistencia.ModificarLineaContratacion(idContratacion, idLinea, idEquipamiento, cantidad, saldo);
        }
        public bool BajaContratacion(int pId)
        {
            return Persistencia.BajaContratacion(pId);
        }

      
        #endregion
    }
}

