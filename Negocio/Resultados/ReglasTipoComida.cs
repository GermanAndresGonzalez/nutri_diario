using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Reglas de composicion agrupadas para mostrar en la vista del dia.
    /// </summary>
    public class ReglasTipoComida
    {
        /// <summary>
        /// Tipo de comida del grupo; null cuando son las reglas generales.
        /// </summary>
        public TipoComida? TipoComida { get; set; }

        /// <summary>
        /// Reglas de composicion del grupo.
        /// </summary>
        public IList<ReglaComposicion> Reglas { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia con la lista de reglas vacia.
        /// </summary>
        public ReglasTipoComida()
        {
            Reglas = new List<ReglaComposicion>();
        }
    }
}
