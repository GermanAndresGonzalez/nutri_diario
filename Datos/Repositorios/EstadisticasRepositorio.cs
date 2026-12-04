using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Consultas;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Consultas de seguimiento para el dispositivo: consumo por grupo
    /// alimentario, cumplimiento por dia y evolucion del peso.
    /// </summary>
    public class EstadisticasRepositorio
    {
        /// <summary>
        /// Cuenta los items ingeridos por grupo alimentario en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Cantidad de items por grupo (puede estar vacia).</returns>
        public IList<ConsumoPorGrupo> ConsumoPorGrupo(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<ConsumoPorGrupo> resultados = new List<ConsumoPorGrupo>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT i.Grupo, COUNT(*) AS Cantidad " +
                    "FROM dbo.ItemIngerido AS i " +
                    "INNER JOIN dbo.RegistroComida AS r ON r.Id = i.RegistroComidaId " +
                    "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                    "GROUP BY i.Grupo ORDER BY i.Grupo", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ConsumoPorGrupo resultado = new ConsumoPorGrupo();

                            resultado.Grupo = LectorHelper.LeerEnum<GrupoAlimentario>(lector, "Grupo");
                            resultado.Cantidad = LectorHelper.LeerInt(lector, "Cantidad");

                            resultados.Add(resultado);
                        }
                    }
                }
            }

            return resultados;
        }

        /// <summary>
        /// Cuenta las comidas evaluadas por fecha y resultado de cumplimiento en
        /// un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Cantidad de comidas por fecha y resultado (puede estar vacia).</returns>
        public IList<CumplimientoPorDia> CumplimientoPorDia(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<CumplimientoPorDia> resultados = new List<CumplimientoPorDia>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT CAST(r.Inicio AS DATE) AS Fecha, e.ResultadoGeneral, COUNT(*) AS Cantidad " +
                    "FROM dbo.RegistroComida AS r " +
                    "INNER JOIN dbo.EvaluacionComida AS e ON e.RegistroComidaId = r.Id " +
                    "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                    "GROUP BY CAST(r.Inicio AS DATE), e.ResultadoGeneral " +
                    "ORDER BY Fecha, e.ResultadoGeneral", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            CumplimientoPorDia resultado = new CumplimientoPorDia();

                            resultado.Fecha = LectorHelper.LeerFecha(lector, "Fecha");
                            resultado.Resultado = LectorHelper.LeerEnum<ResultadoCumplimiento>(lector, "ResultadoGeneral");
                            resultado.Cantidad = LectorHelper.LeerInt(lector, "Cantidad");

                            resultados.Add(resultado);
                        }
                    }
                }
            }

            return resultados;
        }

        /// <summary>
        /// Devuelve los pesos registrados por el dispositivo en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Pesos por fecha (puede estar vacia).</returns>
        public IList<EvolucionPeso> EvolucionPeso(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<EvolucionPeso> resultados = new List<EvolucionPeso>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT p.Fecha, p.PesoKg FROM dbo.RegistroPeso AS p " +
                    "WHERE p.UsuarioId = @UsuarioId AND p.Fecha >= @Desde AND p.Fecha <= @Hasta " +
                    "ORDER BY p.Fecha", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            EvolucionPeso resultado = new EvolucionPeso();

                            resultado.Fecha = LectorHelper.LeerFecha(lector, "Fecha");
                            resultado.PesoKg = LectorHelper.LeerDecimal(lector, "PesoKg");

                            resultados.Add(resultado);
                        }
                    }
                }
            }

            return resultados;
        }
    }
}
