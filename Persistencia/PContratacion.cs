using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Obligatorio.Dominio;
using Obligatorio.Dominio.Entidades;

namespace Obligatorio.Persistencia
{
    public class PContratacion
    {
        private Conexion Conexion = new Conexion();

        public List<Contratacion> ListaContrataciones()
        {
            string sql = "SELECT id, fecha, fecha_inicio, fecha_fin, "
                + "idCliente, idEvento, total FROM dbo.Contratacion ORDER BY id";

            DataSet datos = Conexion.Consultar(sql);
            List<Contratacion> lista = new List<Contratacion>();
            Controladora unaControladora = new Controladora();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int id = Convert.ToInt32(fila["id"]);

                Contratacion unaContratacion = new Contratacion(
                    id,
                    Convert.ToDateTime(fila["fecha"]),
                    Convert.ToDateTime(fila["fecha_inicio"]),
                    Convert.ToDateTime(fila["fecha_fin"]),
                    unaControladora.BuscarCliente(Convert.ToInt32(fila["idCliente"])),
                    unaControladora.BuscarEvento(Convert.ToInt32(fila["idEvento"])),
                    ListaLineasContratacion(id),
                    Convert.ToDecimal(fila["total"])
                );

                lista.Add(unaContratacion);
            }

            return lista;
        }

        public List<LineaContratacion> ListaLineasContratacion(int pIdContratacion)
        {
            string sql = "SELECT id, idEquipamiento, cantidad, subtotal, saldo_pendiente "
                + "FROM dbo.LineaContratacion WHERE idContratacion = "
                + pIdContratacion + " ORDER BY id";

            DataSet datos = Conexion.Consultar(sql);
            List<LineaContratacion> lista = new List<LineaContratacion>();
            Controladora unaControladora = new Controladora();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                LineaContratacion unaLinea = new LineaContratacion(
                    Convert.ToInt32(fila["id"]),
                    unaControladora.BuscarEquipamiento(
                        Convert.ToInt32(fila["idEquipamiento"])),
                    Convert.ToInt32(fila["cantidad"]),
                    Convert.ToDecimal(fila["subtotal"]),
                    Convert.ToDecimal(fila["saldo_pendiente"])
                );

                lista.Add(unaLinea);
            }

            return lista;
        }

        public bool Alta(Contratacion unaContratacion)
        {
            if (unaContratacion.Cliente == null
                || unaContratacion.Evento == null
                || unaContratacion.LineasContratacion == null
                || unaContratacion.LineasContratacion.Count == 0)
            {
                return false;
            }

            decimal total = 0;

            foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
            {
                if (unaLinea.Equipamiento == null || unaLinea.Cantidad <= 0)
                {
                    return false;
                }

                total += unaLinea.SubTotal;
            }

            string sql = "INSERT INTO dbo.Contratacion "
                + "(fecha, fecha_inicio, fecha_fin, idCliente, idEvento, total) "
                + "VALUES (" + FechaSql(unaContratacion.Fecha) + ", "
                + FechaSql(unaContratacion.FechaInicio) + ", "
                + FechaSql(unaContratacion.FechaFin) + ", "
                + unaContratacion.Cliente.Id + ", "
                + unaContratacion.Evento.Id + ", "
                + total.ToString(CultureInfo.InvariantCulture) + "); "
                + "DECLARE @IdContratacion INT = CONVERT(INT, SCOPE_IDENTITY()); ";

            foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
            {
                int idEquipamiento = unaLinea.Equipamiento.Id;
                int cantidad = unaLinea.Cantidad;

                // Descontar el stock solo si hay suficientes unidades.
                sql += "UPDATE dbo.Equipamiento "
                    + "SET cantidad_disponible = cantidad_disponible - " + cantidad + " "
                    + "WHERE id = " + idEquipamiento + " "
                    + "AND cantidad_disponible >= " + cantidad + "; "
                                    + "IF @@ROWCOUNT = 0 "
                    + "THROW 50002, N'No hay suficiente cantidad disponible para el equipamiento "
                    + idEquipamiento + ".', 1; ";

                sql += "INSERT INTO dbo.LineaContratacion "
                    + "(idContratacion, idEquipamiento, cantidad, subtotal, saldo_pendiente) "
                    + "VALUES (@IdContratacion, "
                    + idEquipamiento + ", "
                    + cantidad + ", "
                    + unaLinea.SubTotal.ToString(CultureInfo.InvariantCulture) + ", "
                    + unaLinea.SaldoPendiente.ToString(CultureInfo.InvariantCulture) + "); ";
            }

            return EjecutarEnTransaccion(sql);
        }

        public bool Baja(int pId)
        {
            string sql = $"""
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Contratacion WITH (UPDLOCK, HOLDLOCK)
            WHERE id = {pId}
        )
            THROW 50001, N'La contratación no existe.', 1;

        UPDATE equipo
        SET cantidad_disponible = equipo.cantidad_disponible + unidades.cantidad
        FROM dbo.Equipamiento AS equipo
        INNER JOIN (
            SELECT idEquipamiento, SUM(cantidad) AS cantidad
            FROM dbo.LineaContratacion
            WHERE idContratacion = {pId}
            GROUP BY idEquipamiento
        ) AS unidades ON unidades.idEquipamiento = equipo.id;

        DELETE FROM dbo.LineaContratacion
        WHERE idContratacion = {pId};

        DELETE FROM dbo.Contratacion
        WHERE id = {pId};
        """;

            return EjecutarEnTransaccion(sql);
        }

        public bool Modificar(Contratacion unaContratacion)
        {
            if (unaContratacion.Cliente == null || unaContratacion.Evento == null)
            {
                return false;
            }

            string sql = "UPDATE dbo.Contratacion "
                + "SET fecha = " + FechaSql(unaContratacion.Fecha) + ", "
                + "fecha_inicio = " + FechaSql(unaContratacion.FechaInicio) + ", "
                + "fecha_fin = " + FechaSql(unaContratacion.FechaFin) + ", "
                + "idCliente = " + unaContratacion.Cliente.Id + ", "
                + "idEvento = " + unaContratacion.Evento.Id + " "
                + "WHERE id = " + unaContratacion.Id;

            return Conexion.Ejecutar(sql);
        }

        public bool ModificarLinea(
    int idContratacion, int idLinea, int idEquipamiento, int cantidad, decimal saldo)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad));
            }

            string sql = FormattableString.Invariant($"""
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Contratacion WITH (UPDLOCK, HOLDLOCK)
            WHERE id = {idContratacion}
        )
            THROW 50001, N'La contratación no existe.', 1;

        DECLARE @equipoAnterior INT;
        DECLARE @cantidadAnterior INT;
        DECLARE @subtotalAnterior DECIMAL(19,2);
        DECLARE @subtotalNuevo DECIMAL(19,2);

        SELECT @equipoAnterior = idEquipamiento,
               @cantidadAnterior = cantidad,
               @subtotalAnterior = subtotal
        FROM dbo.LineaContratacion
        WHERE id = {idLinea} AND idContratacion = {idContratacion};

        IF @equipoAnterior IS NULL
            THROW 50003, N'La línea ya no existe en esta contratación.', 1;

        UPDATE dbo.Equipamiento
        SET cantidad_disponible = cantidad_disponible + @cantidadAnterior
        WHERE id = @equipoAnterior;

        UPDATE dbo.Equipamiento
        SET cantidad_disponible = cantidad_disponible - {cantidad}
        WHERE id = {idEquipamiento}
            AND cantidad_disponible >= {cantidad};

        IF @@ROWCOUNT = 0
            THROW 50002, N'No hay stock suficiente para el equipo seleccionado.', 1;

        IF @equipoAnterior = {idEquipamiento}
            SET @subtotalNuevo = ROUND(
                @subtotalAnterior * {cantidad} / @cantidadAnterior, 2
            );
        ELSE
            SELECT @subtotalNuevo = precio_alquiler * {cantidad}
            FROM dbo.Equipamiento
            WHERE id = {idEquipamiento};

        IF {saldo} < 0 OR {saldo} > @subtotalNuevo
            THROW 50005, N'El saldo debe estar entre cero y el subtotal.', 1;

        UPDATE dbo.LineaContratacion
        SET idEquipamiento = {idEquipamiento},
            cantidad = {cantidad},
            subtotal = @subtotalNuevo,
            saldo_pendiente = {saldo}
        WHERE id = {idLinea} AND idContratacion = {idContratacion};

        UPDATE dbo.Contratacion
        SET total = (
            SELECT SUM(subtotal)
            FROM dbo.LineaContratacion
            WHERE idContratacion = {idContratacion}
        )
        WHERE id = {idContratacion};
        """);

            return EjecutarEnTransaccion(sql);
        }

        public int ProximoId()
        {
            string sql = "SELECT ISNULL(MAX(id), 0) + 1 FROM dbo.Contratacion";
            DataSet datos = Conexion.Consultar(sql);

            return Convert.ToInt32(datos.Tables[0].Rows[0][0]);
        }

        private bool EjecutarEnTransaccion(string sql)
        {
            string instrucciones = "SET XACT_ABORT ON; "
                + "BEGIN TRY "
                + "BEGIN TRANSACTION; "
                + sql
                + "COMMIT TRANSACTION; "
                + "END TRY "
                + "BEGIN CATCH "
                + "IF XACT_STATE() <> 0 ROLLBACK TRANSACTION; "
                + "THROW; "
                + "END CATCH;";

            return Conexion.Ejecutar(instrucciones);
        }

        private string FechaSql(DateTime fecha)
        {
            return "'" + fecha.ToString(
                "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "'";
        }
    }
}