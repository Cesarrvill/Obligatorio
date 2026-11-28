
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Obligatorio.Dominio.Entidades;
using EventoTipo = Obligatorio.Dominio.Enums.TipoEvento.TipoEventoEnum;

namespace Obligatorio.Persistencia
{
    public class PEvento
    {
        private readonly Conexion Conexion = new Conexion();

        public List<Evento> ListaEventos()
        {
            string sql = "SELECT Id, Nombre, Fecha, TipoEvento, Ubicacion, "
                + "HoraInicio, HoraFin, CantAsistentes FROM dbo.Evento";

            DataSet datos = Conexion.Consultar(sql);
            List<Evento> lista = new List<Evento>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Evento unEvento = new Evento(
                    Convert.ToInt32(fila["Id"]),
                    (string)fila["Nombre"],
                    Convert.ToDateTime(fila["Fecha"]),
                    (EventoTipo)Convert.ToInt32(fila["TipoEvento"]),
                    (string)fila["Ubicacion"],
                    (TimeSpan)fila["HoraInicio"],
                    (TimeSpan)fila["HoraFin"],
                    Convert.ToInt32(fila["CantAsistentes"])
                );

                lista.Add(unEvento);
            }

            return lista;
        }

        public bool Alta(Evento unEvento)
        {
            string sql = "INSERT INTO dbo.Evento "
                + "(Nombre, Fecha, TipoEvento, Ubicacion, HoraInicio, HoraFin, CantAsistentes) "
                + "VALUES ("
                + TextoSql(unEvento.Nombre) + ", "
                + FechaSql(unEvento.Fecha) + ", "
                + (int)unEvento.TipoEvento + ", "
                + TextoSql(unEvento.Ubicacion) + ", "
                + HoraSql(unEvento.HoraInicio) + ", "
                + HoraSql(unEvento.HoraFin) + ", "
                + unEvento.CantAsistentes + ")";

            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM dbo.Evento WHERE Id = " + pId;

            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(Evento unEvento)
        {
            string sql = "UPDATE dbo.Evento SET "
                + "Nombre = " + TextoSql(unEvento.Nombre) + ", "
                + "Fecha = " + FechaSql(unEvento.Fecha) + ", "
                + "TipoEvento = " + (int)unEvento.TipoEvento + ", "
                + "Ubicacion = " + TextoSql(unEvento.Ubicacion) + ", "
                + "HoraInicio = " + HoraSql(unEvento.HoraInicio) + ", "
                + "HoraFin = " + HoraSql(unEvento.HoraFin) + ", "
                + "CantAsistentes = " + unEvento.CantAsistentes + " "
                + "WHERE Id = " + unEvento.Id;

            return Conexion.Ejecutar(sql);
        }

        public int ProximoId()
        {
            string sql = "SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Evento";
            DataSet datos = Conexion.Consultar(sql);

            return Convert.ToInt32(datos.Tables[0].Rows[0][0]);
        }

        private static string TextoSql(string texto)
        {
            return "N'" + texto.Replace("'", "''") + "'";
        }

        private static string FechaSql(DateTime fecha)
        {
            return "'" + fecha.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";
        }

        private static string HoraSql(TimeSpan hora)
        {
            return "'" + hora.ToString("c", CultureInfo.InvariantCulture) + "'";
        }
    }
}