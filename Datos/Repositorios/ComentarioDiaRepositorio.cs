using System;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Acceso a datos del comentario diario del dispositivo. Cada dispositivo
    /// tiene a lo sumo un comentario por dia.
    /// </summary>
    public class ComentarioDiaRepositorio
    {
        /// <summary>
        /// Obtiene el comentario del dispositivo para una fecha.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="fecha">Dia a consultar (se usa solo la parte de fecha).</param>
        /// <returns>El comentario o null si no existe.</returns>
        public ComentarioDia ObtenerPorFecha(Guid usuarioId, DateTime fecha)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT c.Id, c.FechaCreacion, c.UsuarioId, c.Fecha, c.Texto FROM dbo.ComentarioDia AS c " +
                    "WHERE c.UsuarioId = @UsuarioId AND c.Fecha = @Fecha", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, fecha.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        return MapearComentario(lector);
                    }
                }
            }
        }

        /// <summary>
        /// Guarda el comentario del dia: lo actualiza si ya existe o lo inserta
        /// si es nuevo. Asigna el Id generado a la entidad.
        /// </summary>
        /// <param name="comentario">Comentario a guardar, con UsuarioId y Fecha asignados.</param>
        /// <returns>True si se guardo correctamente.</returns>
        public bool Guardar(ComentarioDia comentario)
        {
            if (comentario == null)
            {
                throw new ArgumentNullException("comentario");
            }

            if (comentario.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("El comentario debe tener un UsuarioId asignado.", "comentario");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int existente = ObtenerIdExistente(conexion, transaccion, comentario.UsuarioId, comentario.Fecha);

                        if (existente > 0)
                        {
                            using (SqlCommand comando = new SqlCommand(
                                "UPDATE dbo.ComentarioDia SET Texto = @Texto WHERE Id = @Id", conexion, transaccion))
                            {
                                LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, existente);
                                LectorHelper.AgregarParametro(comando, "@Texto", SqlDbType.NVarChar, 1000, comentario.Texto);
                                comando.ExecuteNonQuery();
                            }

                            comentario.Id = existente;
                        }
                        else
                        {
                            using (SqlCommand comando = new SqlCommand(
                                "INSERT INTO dbo.ComentarioDia (FechaCreacion, UsuarioId, Fecha, Texto) " +
                                "VALUES (@FechaCreacion, @UsuarioId, @Fecha, @Texto); " +
                                "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                            {
                                LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, comentario.FechaCreacion);
                                LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, comentario.UsuarioId);
                                LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, comentario.Fecha.Date);
                                LectorHelper.AgregarParametro(comando, "@Texto", SqlDbType.NVarChar, 1000, comentario.Texto);

                                comentario.Id = Convert.ToInt32(comando.ExecuteScalar());
                            }
                        }

                        transaccion.Commit();
                        return true;
                    }
                    catch
                    {
                        Revertir(transaccion);
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Devuelve el Id del comentario del dia si ya existe, o cero.
        /// </summary>
        private static int ObtenerIdExistente(SqlConnection conexion, SqlTransaction transaccion, Guid usuarioId, DateTime fecha)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT Id FROM dbo.ComentarioDia WHERE UsuarioId = @UsuarioId AND Fecha = @Fecha", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, fecha.Date);

                object resultado = comando.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(resultado);
            }
        }

        /// <summary>
        /// Deshace la transaccion si todavia esta activa.
        /// </summary>
        private static void Revertir(SqlTransaction transaccion)
        {
            try
            {
                transaccion.Rollback();
            }
            catch (InvalidOperationException)
            {
                // La transaccion ya estaba confirmada o deshecha: no hay nada que revertir.
            }
        }

        /// <summary>
        /// Construye un comentario a partir de la fila actual del lector.
        /// </summary>
        private static ComentarioDia MapearComentario(SqlDataReader lector)
        {
            ComentarioDia comentario = new ComentarioDia();

            comentario.Id = LectorHelper.LeerInt(lector, "Id");
            comentario.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            comentario.UsuarioId = LectorHelper.LeerGuid(lector, "UsuarioId");
            comentario.Fecha = LectorHelper.LeerFecha(lector, "Fecha");
            comentario.Texto = LectorHelper.LeerString(lector, "Texto");

            return comentario;
        }
    }
}
