using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Acceso a datos de los registros de peso del dispositivo.
    /// </summary>
    public class RegistroPesoRepositorio
    {
        private const string ColumnasPeso =
            "p.Id, p.FechaCreacion, p.UsuarioId, p.Fecha, p.PesoKg, p.Nota";

        /// <summary>
        /// Inserta un registro de peso del dispositivo.
        /// </summary>
        /// <param name="registro">Registro a insertar, con UsuarioId asignado.</param>
        /// <returns>Identificador generado para el registro.</returns>
        public int Insertar(RegistroPeso registro)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            if (registro.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("El registro de peso debe tener un UsuarioId asignado.", "registro");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.RegistroPeso (FechaCreacion, UsuarioId, Fecha, PesoKg, Nota) " +
                    "VALUES (@FechaCreacion, @UsuarioId, @Fecha, @PesoKg, @Nota); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, registro.FechaCreacion);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, registro.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, registro.Fecha.Date);
                    LectorHelper.AgregarParametro(comando, "@PesoKg", SqlDbType.Decimal, registro.PesoKg);
                    LectorHelper.AgregarParametro(comando, "@Nota", SqlDbType.NVarChar, 1000, registro.Nota);

                    registro.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
            }

            return registro.Id;
        }

        /// <summary>
        /// Actualiza un registro de peso del dispositivo.
        /// </summary>
        /// <param name="registro">Registro a actualizar, con Id y UsuarioId asignados.</param>
        /// <returns>True si el registro existia y pertenecia al dispositivo.</returns>
        public bool Actualizar(RegistroPeso registro)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            if (registro.UsuarioId == Guid.Empty)
            {
                return false;
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "UPDATE dbo.RegistroPeso SET Fecha = @Fecha, PesoKg = @PesoKg, Nota = @Nota " +
                    "WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, registro.Id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, registro.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, registro.Fecha.Date);
                    LectorHelper.AgregarParametro(comando, "@PesoKg", SqlDbType.Decimal, registro.PesoKg);
                    LectorHelper.AgregarParametro(comando, "@Nota", SqlDbType.NVarChar, 1000, registro.Nota);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Elimina un registro de peso del dispositivo.
        /// </summary>
        /// <param name="id">Identificador del registro.</param>
        /// <param name="usuarioId">Dispositivo duenio del registro.</param>
        /// <returns>True si el registro existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "DELETE FROM dbo.RegistroPeso WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Lista los registros de peso del dispositivo dentro de un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de registros ordenada por fecha.</returns>
        public IList<RegistroPeso> ListarPorRango(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<RegistroPeso> registros = new List<RegistroPeso>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasPeso + " FROM dbo.RegistroPeso AS p " +
                    "WHERE p.UsuarioId = @UsuarioId AND p.Fecha >= @Desde AND p.Fecha <= @Hasta " +
                    "ORDER BY p.Fecha, p.Id", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            registros.Add(MapearRegistro(lector));
                        }
                    }
                }
            }

            return registros;
        }

        /// <summary>
        /// Construye un registro de peso a partir de la fila actual del lector.
        /// </summary>
        private static RegistroPeso MapearRegistro(SqlDataReader lector)
        {
            RegistroPeso registro = new RegistroPeso();

            registro.Id = LectorHelper.LeerInt(lector, "Id");
            registro.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            registro.UsuarioId = LectorHelper.LeerGuid(lector, "UsuarioId");
            registro.Fecha = LectorHelper.LeerFecha(lector, "Fecha");
            registro.PesoKg = LectorHelper.LeerDecimal(lector, "PesoKg");
            registro.Nota = LectorHelper.LeerString(lector, "Nota");

            return registro;
        }
    }
}
