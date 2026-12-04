using System;
using System.Collections.Generic;
using ConteoDatos = NutriDiario.Datos.Consultas.CumplimientoPorDia;
using ConsumoDatos = NutriDiario.Datos.Consultas.ConsumoPorGrupo;
using EvolucionDatos = NutriDiario.Datos.Consultas.EvolucionPeso;
using NutriDiario.Datos.Repositorios;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Negocio.Evaluacion;
using NutriDiario.Negocio.Resultados;

namespace NutriDiario.Negocio.Servicios
{
    /// <summary>
    /// Servicio de estadisticas: evolucion del peso, cumplimiento por dia y por
    /// semana, y consumo por grupo alimentario.
    /// </summary>
    public class EstadisticasServicio
    {
        private readonly EstadisticasRepositorio estadisticas;

        /// <summary>
        /// Crea el servicio con el repositorio de estadisticas.
        /// </summary>
        /// <param name="estadisticas">Repositorio de estadisticas.</param>
        public EstadisticasServicio(EstadisticasRepositorio estadisticas)
        {
            if (estadisticas == null)
            {
                throw new ArgumentNullException("estadisticas");
            }

            this.estadisticas = estadisticas;
        }

        /// <summary>
        /// Devuelve los puntos de la evolucion del peso en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de puntos ordenada por fecha.</returns>
        public IList<PuntoPeso> EvolucionPeso(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<PuntoPeso> puntos = new List<PuntoPeso>();

            foreach (EvolucionDatos fila in estadisticas.EvolucionPeso(usuarioId, desde, hasta))
            {
                PuntoPeso punto = new PuntoPeso();
                punto.Fecha = fila.Fecha;
                punto.PesoKg = fila.PesoKg;
                puntos.Add(punto);
            }

            return puntos;
        }

        /// <summary>
        /// Devuelve el cumplimiento de las ultimas semanas, de la mas antigua a
        /// la actual. Cada semana va de lunes a domingo.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="semanas">Cantidad de semanas a devolver.</param>
        /// <returns>Lista con el cumplimiento por semana.</returns>
        public IList<CumplimientoSemanal> CumplimientoSemanal(Guid usuarioId, int semanas)
        {
            if (semanas <= 0)
            {
                throw new ArgumentException("La cantidad de semanas debe ser mayor a cero.", "semanas");
            }

            DateTime inicioSemanaActual = InicioDeSemana(Reloj.Hoy);
            List<CumplimientoSemanal> resultado = new List<CumplimientoSemanal>();

            for (int i = semanas - 1; i >= 0; i--)
            {
                DateTime inicio = inicioSemanaActual.AddDays(-7 * i);
                DateTime fin = inicio.AddDays(6);

                CumplimientoSemanal semana = new CumplimientoSemanal();
                semana.InicioSemana = inicio;
                semana.FinSemana = fin;

                foreach (ConteoDatos fila in estadisticas.CumplimientoPorDia(usuarioId, inicio, fin))
                {
                    semana.Total += fila.Cantidad;

                    if (fila.Resultado == ResultadoCumplimiento.Cumple)
                    {
                        semana.Cumple += fila.Cantidad;
                    }
                    else if (fila.Resultado == ResultadoCumplimiento.Parcial)
                    {
                        semana.Parcial += fila.Cantidad;
                    }
                    else
                    {
                        semana.NoCumple += fila.Cantidad;
                    }
                }

                semana.Porcentaje = CalculadoraCumplimiento.Porcentaje(semana.Cumple, semana.Parcial, semana.Total);
                resultado.Add(semana);
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve el cumplimiento por dia en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista ordenada por fecha.</returns>
        public IList<CumplimientoDia> CumplimientoPorDia(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            Dictionary<DateTime, CumplimientoDia> porFecha = new Dictionary<DateTime, CumplimientoDia>();
            List<DateTime> orden = new List<DateTime>();

            foreach (ConteoDatos fila in estadisticas.CumplimientoPorDia(usuarioId, desde, hasta))
            {
                CumplimientoDia dia;

                if (!porFecha.TryGetValue(fila.Fecha, out dia))
                {
                    dia = new CumplimientoDia();
                    dia.Fecha = fila.Fecha;
                    porFecha.Add(fila.Fecha, dia);
                    orden.Add(fila.Fecha);
                }

                dia.Total += fila.Cantidad;

                if (fila.Resultado == ResultadoCumplimiento.Cumple)
                {
                    dia.Cumple += fila.Cantidad;
                }
                else if (fila.Resultado == ResultadoCumplimiento.Parcial)
                {
                    dia.Parcial += fila.Cantidad;
                }
                else
                {
                    dia.NoCumple += fila.Cantidad;
                }
            }

            orden.Sort();

            List<CumplimientoDia> resultado = new List<CumplimientoDia>();

            foreach (DateTime fecha in orden)
            {
                CumplimientoDia dia = porFecha[fecha];
                dia.Porcentaje = CalculadoraCumplimiento.Porcentaje(dia.Cumple, dia.Parcial, dia.Total);
                resultado.Add(dia);
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve la cantidad de items consumidos por grupo alimentario en un
        /// rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de consumo por grupo.</returns>
        public IList<ConsumoGrupo> ConsumoPorGrupo(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<ConsumoGrupo> resultado = new List<ConsumoGrupo>();

            foreach (ConsumoDatos fila in estadisticas.ConsumoPorGrupo(usuarioId, desde, hasta))
            {
                ConsumoGrupo consumo = new ConsumoGrupo();
                consumo.Grupo = fila.Grupo;
                consumo.Cantidad = fila.Cantidad;
                resultado.Add(consumo);
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve el lunes de la semana de la fecha indicada.
        /// </summary>
        private static DateTime InicioDeSemana(DateTime fecha)
        {
            int desplazamiento = ((int)fecha.DayOfWeek + 6) % 7;
            return fecha.Date.AddDays(-desplazamiento);
        }
    }
}
