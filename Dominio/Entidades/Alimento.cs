using System;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Alimento del catalogo. Puede ser un alimento precargado del sistema o uno
    /// creado por el usuario.
    /// </summary>
    public class Alimento : EntidadBase
    {
        /// <summary>
        /// Identificador del usuario duenio del alimento; nulo si es un alimento
        /// precargado del sistema.
        /// </summary>
        public Guid? UsuarioId { get; set; }

        /// <summary>
        /// Nombre del alimento.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Grupo alimentario al que pertenece el alimento.
        /// </summary>
        public GrupoAlimentario Grupo { get; set; }

        /// <summary>
        /// Clasificacion del alimento segun la dieta.
        /// </summary>
        public ClasificacionAlimento Clasificacion { get; set; }

        /// <summary>
        /// Indica si el alimento es precargado del sistema (no pertenece a un usuario).
        /// </summary>
        public bool EsPrecargado
        {
            get { return !UsuarioId.HasValue; }
        }

        /// <summary>
        /// Inicializa una nueva instancia del alimento.
        /// </summary>
        public Alimento()
        {
        }
    }
}
