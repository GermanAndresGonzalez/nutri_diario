using System;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Acceso a datos de la evaluacion de cumplimiento de una comida. Reemplaza
    /// la evaluacion anterior del mismo registro, si existia.
    /// </summary>
    public class EvaluacionRepositorio
    {
        /// <summary>
        /// Guarda la evaluacion de una comida: borra la evaluacion anterior de
        /// ese registro y vuelve a insertar la evaluacion con su detalle, en una
        /// transaccion. El registro de comida debe pertenecer al dispositivo.
        /// </summary>
        /// <param name="evaluacion">Evaluacion a guardar, con RegistroComidaId asignado.</param>
        /// <param name="usuarioId">Dispositivo duenio del registro evaluado.</param>
        /// <returns>True si el registro pertenece al dispositivo y se guardo.</returns>
        public bool Guardar(EvaluacionComida evaluacion, Guid usuarioId)
        {
            if (evaluacion == null)
            {
                throw new ArgumentNullException("evaluacion");
            }

            if (evaluacion.RegistroComidaId <= 0)
            {
                throw new ArgumentException("La evaluacion debe tener un RegistroComidaId valido.", "evaluacion");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        if (!PerteneceAlUsuario(conexion, transaccion, evaluacion.RegistroComidaId, usuarioId))
                        {
                            Revertir(transaccion);
                            return false;
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "DELETE er FROM dbo.EvaluacionRegla AS er " +
                            "INNER JOIN dbo.EvaluacionComida AS e ON e.Id = er.EvaluacionComidaId " +
                            "WHERE e.RegistroComidaId = @RegistroComidaId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, evaluacion.RegistroComidaId);
                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "DELETE FROM dbo.EvaluacionComida WHERE RegistroComidaId = @RegistroComidaId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, evaluacion.RegistroComidaId);
                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "INSERT INTO dbo.EvaluacionComida (FechaCreacion, RegistroComidaId, ResultadoGeneral, FechaEvaluacion) " +
                            "VALUES (@FechaCreacion, @RegistroComidaId, @ResultadoGeneral, @FechaEvaluacion); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, evaluacion.FechaCreacion);
                            LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, evaluacion.RegistroComidaId);
                            LectorHelper.AgregarParametro(comando, "@ResultadoGeneral", SqlDbType.Int, evaluacion.ResultadoGeneral);
                            LectorHelper.AgregarParametro(comando, "@FechaEvaluacion", SqlDbType.DateTime2, evaluacion.FechaEvaluacion);

                            evaluacion.Id = Convert.ToInt32(comando.ExecuteScalar());
                        }

                        InsertarDetalles(conexion, transaccion, evaluacion);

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
        /// Verifica que el registro de comida exista y pertenezca al dispositivo.
        /// </summary>
        private static bool PerteneceAlUsuario(SqlConnection conexion, SqlTransaction transaccion, int registroComidaId, Guid usuarioId)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.RegistroComida WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, registroComidaId);
                LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                return Convert.ToInt32(comando.ExecuteScalar()) > 0;
            }
        }

        /// <summary>
        /// Inserta el detalle de reglas evaluadas.
        /// </summary>
        private static void InsertarDetalles(SqlConnection conexion, SqlTransaction transaccion, EvaluacionComida evaluacion)
        {
            if (evaluacion.Detalles == null)
            {
                return;
            }

            foreach (EvaluacionRegla detalle in evaluacion.Detalles)
            {
                detalle.EvaluacionComidaId = evaluacion.Id;

                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.EvaluacionRegla (FechaCreacion, EvaluacionComidaId, Descripcion, Resultado, ValorEsperado, " +
                    "ValorObtenido, Mensaje, ReglaComposicionId, RestriccionId, ProtocoloId) " +
                    "VALUES (@FechaCreacion, @EvaluacionComidaId, @Descripcion, @Resultado, @ValorEsperado, @ValorObtenido, " +
                    "@Mensaje, @ReglaComposicionId, @RestriccionId, @ProtocoloId); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                {
                    LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, detalle.FechaCreacion);
                    LectorHelper.AgregarParametro(comando, "@EvaluacionComidaId", SqlDbType.Int, detalle.EvaluacionComidaId);
                    LectorHelper.AgregarParametro(comando, "@Descripcion", SqlDbType.NVarChar, 250, detalle.Descripcion);
                    LectorHelper.AgregarParametro(comando, "@Resultado", SqlDbType.Int, detalle.Resultado);
                    LectorHelper.AgregarParametro(comando, "@ValorEsperado", SqlDbType.NVarChar, 100, detalle.ValorEsperado);
                    LectorHelper.AgregarParametro(comando, "@ValorObtenido", SqlDbType.NVarChar, 100, detalle.ValorObtenido);
                    LectorHelper.AgregarParametro(comando, "@Mensaje", SqlDbType.NVarChar, 250, detalle.Mensaje);
                    LectorHelper.AgregarParametro(comando, "@ReglaComposicionId", SqlDbType.Int, detalle.ReglaComposicionId);
                    LectorHelper.AgregarParametro(comando, "@RestriccionId", SqlDbType.Int, detalle.RestriccionId);
                    LectorHelper.AgregarParametro(comando, "@ProtocoloId", SqlDbType.Int, detalle.ProtocoloId);

                    detalle.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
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
    }
}
