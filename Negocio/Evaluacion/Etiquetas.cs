using System;
using System.Globalization;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Evaluacion
{
    /// <summary>
    /// Textos de presentacion para enumeraciones, horas y porcentajes. Se usan
    /// en los mensajes que ve el usuario, por eso llevan tildes.
    /// </summary>
    public static class Etiquetas
    {
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-AR");

        /// <summary>
        /// Devuelve el nombre visible del grupo alimentario.
        /// </summary>
        /// <param name="grupo">Grupo alimentario.</param>
        /// <returns>Nombre en plural para mostrar al usuario.</returns>
        public static string Grupo(GrupoAlimentario grupo)
        {
            switch (grupo)
            {
                case GrupoAlimentario.VerduraVerde:
                    return "Verduras";
                case GrupoAlimentario.Proteina:
                    return "Proteínas";
                case GrupoAlimentario.Almidon:
                    return "Almidones";
                case GrupoAlimentario.Grasa:
                    return "Grasas";
                case GrupoAlimentario.Fruta:
                    return "Frutas";
                case GrupoAlimentario.Lacteo:
                    return "Lácteos";
                case GrupoAlimentario.Dulce:
                    return "Dulces";
                case GrupoAlimentario.Bebida:
                    return "Bebidas";
                case GrupoAlimentario.BebidaAlcoholica:
                    return "Bebidas alcohólicas";
                default:
                    return "Otros";
            }
        }

        /// <summary>
        /// Devuelve el nombre visible del tipo de comida.
        /// </summary>
        /// <param name="tipo">Tipo de comida.</param>
        /// <returns>Nombre para mostrar al usuario.</returns>
        public static string NombreTipoComida(TipoComida tipo)
        {
            switch (tipo)
            {
                case TipoComida.Desayuno:
                    return "Desayuno";
                case TipoComida.Almuerzo:
                    return "Almuerzo";
                case TipoComida.Merienda:
                    return "Merienda";
                case TipoComida.Cena:
                    return "Cena";
                case TipoComida.Colacion:
                    return "Colación";
                default:
                    return "Comida";
            }
        }

        /// <summary>
        /// Devuelve el nombre visible de la preparacion.
        /// </summary>
        /// <param name="preparacion">Preparacion.</param>
        /// <returns>Nombre para mostrar al usuario.</returns>
        public static string NombrePreparacion(Preparacion preparacion)
        {
            switch (preparacion)
            {
                case Preparacion.Hervido:
                    return "hervido";
                case Preparacion.Grillado:
                    return "grillado";
                case Preparacion.Frito:
                    return "frito";
                case Preparacion.Horno:
                    return "al horno";
                case Preparacion.Crudo:
                    return "crudo";
                default:
                    return "otra preparación";
            }
        }

        /// <summary>
        /// Formatea una hora del dia como HH:mm.
        /// </summary>
        /// <param name="hora">Hora a mostrar.</param>
        /// <returns>Hora en formato HH:mm.</returns>
        public static string Hora(TimeSpan hora)
        {
            return hora.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formatea una cantidad de horas con un decimal y coma decimal.
        /// </summary>
        /// <param name="horas">Horas a mostrar.</param>
        /// <returns>Cantidad con un decimal.</returns>
        public static string Horas(decimal horas)
        {
            return horas.ToString("0.0", Cultura);
        }

        /// <summary>
        /// Formatea un porcentaje sin decimales innecesarios.
        /// </summary>
        /// <param name="valor">Porcentaje a mostrar.</param>
        /// <returns>Porcentaje sin ceros de mas.</returns>
        public static string Porcentaje(decimal valor)
        {
            return valor.ToString("0.#", Cultura);
        }

        /// <summary>
        /// Redondea un porcentaje al entero mas cercano para mostrarlo.
        /// </summary>
        /// <param name="valor">Porcentaje a redondear.</param>
        /// <returns>Porcentaje entero como texto.</returns>
        public static string PorcentajeEntero(decimal valor)
        {
            return Math.Round(valor, 0, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
