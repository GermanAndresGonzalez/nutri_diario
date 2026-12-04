using System;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Clase base de todas las entidades del dominio: aporta el identificador
    /// interno y la fecha de creacion del registro.
    /// </summary>
    public abstract class EntidadBase
    {
        /// <summary>
        /// Identificador interno de la entidad en la base de datos.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Fecha y hora en que se creo el registro.
        /// </summary>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la entidad con la fecha de creacion
        /// establecida en el momento actual.
        /// </summary>
        public EntidadBase()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}
