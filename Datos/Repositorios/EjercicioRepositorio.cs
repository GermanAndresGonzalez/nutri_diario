using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Acceso a datos de las actividades fisicas registradas por el dispositivo.
    /// </summary>
    public class EjercicioRepositorio
    {
        private const string ColumnasEjercicio =
            "e.Id, e.FechaCreacion, e.UsuarioId, e.Fecha, e.Tipo, e.DuracionMinutos, e.Intensidad, e.Comentarios";

        /// <summary>
        /// Inserta un ejercicio del dispositivo.
        /// </summary>
        /// <param name="ejercicio">Ejercicio a insertar, con UsuarioId asignado.</param>
        /// <returns>Identificador generado para el ejercicio.</returns>
        public int Insertar(Ejercicio ejercicio)
        {
            if (ejercicio == null)
            {
                throw new ArgumentNullException("ejercicio");
            }

            if (ejercicio.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("El ejercicio debe tener un UsuarioId asignado.", "ejercicio");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.Ejercicio (FechaCreacion, UsuarioId, Fecha, Tipo, DuracionMinutos, Intensidad, Comentarios) " +
                    "VALUES (@FechaCreacion, @UsuarioId, @Fecha, @Tipo, @DuracionMinutos, @Intensidad, @Comentarios); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, ejercicio.FechaCreacion);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, ejercicio.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, ejercicio.Fecha.Date);
                    LectorHelper.AgregarParametro(comando, "@Tipo", SqlDbType.Int, ejercicio.Tipo);
                    LectorHelper.AgregarParametro(comando, "@DuracionMinutos", SqlDbType.Int, ejercicio.DuracionMinutos);
                    LectorHelper.AgregarParametro(comando, "@Intensidad", SqlDbType.Int, ejercicio.Intensidad);
                    LectorHelper.AgregarParametro(comando, "@Comentarios", SqlDbType.NVarChar, 1000, ejercicio.Comentarios);

                    ejercicio.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
            }

            return ejercicio.Id;
        }

        /// <summary>
        /// Actualiza un ejercicio del dispositivo.
        /// </summary>
        /// <param name="ejercicio">Ejercicio a actualizar, con Id y UsuarioId asignados.</param>
        /// <returns>True si el ejercicio existia y pertenecia al dispositivo.</returns>
        public bool Actualizar(Ejercicio ejercicio)
        {
            if (ejercicio == null)
            {
                throw new ArgumentNullException("ejercicio");
            }

            if (ejercicio.UsuarioId == Guid.Empty)
            {
                return false;
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "UPDATE dbo.Ejercicio SET Fecha = @Fecha, Tipo = @Tipo, DuracionMinutos = @DuracionMinutos, " +
                    "Intensidad = @Intensidad, Comentarios = @Comentarios " +
                    "WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, ejercicio.Id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, ejercicio.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, ejercicio.Fecha.Date);
                    LectorHelper.AgregarParametro(comando, "@Tipo", SqlDbType.Int, ejercicio.Tipo);
                    LectorHelper.AgregarParametro(comando, "@DuracionMinutos", SqlDbType.Int, ejercicio.DuracionMinutos);
                    LectorHelper.AgregarParametro(comando, "@Intensidad", SqlDbType.Int, ejercicio.Intensidad);
                    LectorHelper.AgregarParametro(comando, "@Comentarios", SqlDbType.NVarChar, 1000, ejercicio.Comentarios);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Elimina un ejercicio del dispositivo.
        /// </summary>
        /// <param name="id">Identificador del ejercicio.</param>
        /// <param name="usuarioId">Dispositivo duenio del ejercicio.</param>
        /// <returns>True si el ejercicio existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "DELETE FROM dbo.Ejercicio WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Lista los ejercicios del dispositivo dentro de un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de ejercicios ordenada por fecha.</returns>
        public IList<Ejercicio> ListarPorRango(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<Ejercicio> ejercicios = new List<Ejercicio>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasEjercicio + " FROM dbo.Ejercicio AS e " +
                    "WHERE e.UsuarioId = @UsuarioId AND e.Fecha >= @Desde AND e.Fecha <= @Hasta " +
                    "ORDER BY e.Fecha, e.Id", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ejercicios.Add(MapearEjercicio(lector));
                        }
                    }
                }
            }

            return ejercicios;
        }

        /// <summary>
        /// Construye un ejercicio a partir de la fila actual del lector.
        /// </summary>
        private static Ejercicio MapearEjercicio(SqlDataReader lector)
        {
            Ejercicio ejercicio = new Ejercicio();

            ejercicio.Id = LectorHelper.LeerInt(lector, "Id");
            ejercicio.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            ejercicio.UsuarioId = LectorHelper.LeerGuid(lector, "UsuarioId");
            ejercicio.Fecha = LectorHelper.LeerFecha(lector, "Fecha");
            ejercicio.Tipo = LectorHelper.LeerEnum<TipoEjercicio>(lector, "Tipo");
            ejercicio.DuracionMinutos = LectorHelper.LeerInt(lector, "DuracionMinutos");
            ejercicio.Intensidad = LectorHelper.LeerEnum<IntensidadEjercicio>(lector, "Intensidad");
            ejercicio.Comentarios = LectorHelper.LeerString(lector, "Comentarios");

            return ejercicio;
        }
    }
}
