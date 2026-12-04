using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Negocio.Evaluacion;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Listas de opciones para los desplegables de la UI, con los textos de
    /// Etiquetas y los valores de las enumeraciones.
    /// </summary>
    public static class Listas
    {
        /// <summary>
        /// Tipos de comida.
        /// </summary>
        public static IList<Opcion> TiposComida()
        {
            List<Opcion> opciones = new List<Opcion>();

            foreach (TipoComida tipo in Enum.GetValues(typeof(TipoComida)))
            {
                opciones.Add(new Opcion((int)tipo, Etiquetas.NombreTipoComida(tipo)));
            }

            return opciones;
        }

        /// <summary>
        /// Grupos alimentarios.
        /// </summary>
        public static IList<Opcion> Grupos()
        {
            List<Opcion> opciones = new List<Opcion>();

            foreach (GrupoAlimentario grupo in Enum.GetValues(typeof(GrupoAlimentario)))
            {
                opciones.Add(new Opcion((int)grupo, Etiquetas.Grupo(grupo)));
            }

            return opciones;
        }

        /// <summary>
        /// Preparaciones.
        /// </summary>
        public static IList<Opcion> Preparaciones()
        {
            List<Opcion> opciones = new List<Opcion>();

            foreach (Preparacion preparacion in Enum.GetValues(typeof(Preparacion)))
            {
                opciones.Add(new Opcion((int)preparacion, PreparacionTexto(preparacion)));
            }

            return opciones;
        }

        /// <summary>
        /// Unidades de cantidad.
        /// </summary>
        public static IList<Opcion> Unidades()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)UnidadCantidad.PorcentajePlato, "% del plato"));
            opciones.Add(new Opcion((int)UnidadCantidad.Gramos, "Gramos (g)"));

            return opciones;
        }

        /// <summary>
        /// Tipos de protocolo.
        /// </summary>
        public static IList<Opcion> TiposProtocolo()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)TipoProtocolo.HorariosFijos, "Horarios fijos de comidas"));
            opciones.Add(new Opcion((int)TipoProtocolo.AyunoIntermitente, "Ayuno intermitente"));
            opciones.Add(new Opcion((int)TipoProtocolo.Libre, "Libre"));

            return opciones;
        }

        /// <summary>
        /// Modos de medicion de una regla.
        /// </summary>
        public static IList<Opcion> Modos()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)ModoMedicion.Visual, "Visual (% del plato)"));
            opciones.Add(new Opcion((int)ModoMedicion.Cantidad, "Cantidad (gramos)"));

            return opciones;
        }

        /// <summary>
        /// Tipos de restriccion.
        /// </summary>
        public static IList<Opcion> TiposRestriccion()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)TipoRestriccion.AlimentoProhibido, "Alimento prohibido"));
            opciones.Add(new Opcion((int)TipoRestriccion.AlimentoLimitado, "Alimento limitado"));
            opciones.Add(new Opcion((int)TipoRestriccion.PreparacionNoPermitida, "Preparación no permitida"));
            opciones.Add(new Opcion((int)TipoRestriccion.Horario, "Horario"));
            opciones.Add(new Opcion((int)TipoRestriccion.FrecuenciaMaximaSemanal, "Frecuencia máxima semanal"));

            return opciones;
        }

        /// <summary>
        /// Tipos de ejercicio.
        /// </summary>
        public static IList<Opcion> TiposEjercicio()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)TipoEjercicio.Caminata, "Caminata"));
            opciones.Add(new Opcion((int)TipoEjercicio.Gimnasio, "Gimnasio"));
            opciones.Add(new Opcion((int)TipoEjercicio.Bicicleta, "Bicicleta"));
            opciones.Add(new Opcion((int)TipoEjercicio.Natacion, "Natación"));
            opciones.Add(new Opcion((int)TipoEjercicio.Otro, "Otro"));

            return opciones;
        }

        /// <summary>
        /// Intensidades de ejercicio.
        /// </summary>
        public static IList<Opcion> Intensidades()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)IntensidadEjercicio.Baja, "Baja"));
            opciones.Add(new Opcion((int)IntensidadEjercicio.Media, "Media"));
            opciones.Add(new Opcion((int)IntensidadEjercicio.Alta, "Alta"));

            return opciones;
        }

        /// <summary>
        /// Clasificaciones de alimento.
        /// </summary>
        public static IList<Opcion> Clasificaciones()
        {
            List<Opcion> opciones = new List<Opcion>();

            opciones.Add(new Opcion((int)ClasificacionAlimento.SinClasificar, "Sin clasificar"));
            opciones.Add(new Opcion((int)ClasificacionAlimento.Recomendado, "Recomendado"));
            opciones.Add(new Opcion((int)ClasificacionAlimento.Neutro, "Neutro"));
            opciones.Add(new Opcion((int)ClasificacionAlimento.NoDeseable, "No deseable"));

            return opciones;
        }

        /// <summary>
        /// Devuelve el nombre visible de una preparacion.
        /// </summary>
        /// <param name="preparacion">Preparacion.</param>
        /// <returns>Texto para el usuario.</returns>
        public static string PreparacionTexto(Preparacion preparacion)
        {
            switch (preparacion)
            {
                case Preparacion.Hervido:
                    return "Hervido";
                case Preparacion.Grillado:
                    return "Grillado";
                case Preparacion.Frito:
                    return "Frito";
                case Preparacion.Horno:
                    return "Horno";
                case Preparacion.Crudo:
                    return "Crudo";
                default:
                    return "Otro";
            }
        }
    }
}
