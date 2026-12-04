using NutriDiario.Datos.Repositorios;
using NutriDiario.Negocio.Servicios;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Fabrica de servicios de negocio. Crea los repositorios y servicios en
    /// cada request, sin contenedor de dependencias.
    /// </summary>
    public static class Servicios
    {
        /// <summary>
        /// Crea el servicio de dietas.
        /// </summary>
        /// <returns>Servicio listo para usar.</returns>
        public static DietaServicio CrearDieta()
        {
            return new DietaServicio(new DietaRepositorio());
        }

        /// <summary>
        /// Crea el servicio del diario alimentario.
        /// </summary>
        /// <returns>Servicio listo para usar.</returns>
        public static DiarioServicio CrearDiario()
        {
            return new DiarioServicio(
                new AlimentoRepositorio(),
                new DietaRepositorio(),
                new RegistroComidaRepositorio(),
                new EvaluacionRepositorio(),
                new ComentarioDiaRepositorio(),
                new EjercicioRepositorio());
        }

        /// <summary>
        /// Crea el servicio de seguimiento (peso, ejercicio y comentario).
        /// </summary>
        /// <returns>Servicio listo para usar.</returns>
        public static SeguimientoServicio CrearSeguimiento()
        {
            return new SeguimientoServicio(
                new RegistroPesoRepositorio(),
                new EjercicioRepositorio(),
                new ComentarioDiaRepositorio());
        }

        /// <summary>
        /// Crea el servicio de estadisticas.
        /// </summary>
        /// <returns>Servicio listo para usar.</returns>
        public static EstadisticasServicio CrearEstadisticas()
        {
            return new EstadisticasServicio(new EstadisticasRepositorio());
        }
    }
}
