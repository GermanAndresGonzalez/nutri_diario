using System;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Registro de peso corporal del usuario.
    /// </summary>
    public class RegistroPeso : EntidadUsuario
    {
        /// <summary>
        /// Fecha del registro de peso. Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Peso registrado, expresado en kilogramos.
        /// </summary>
        public decimal PesoKg { get; set; }

        /// <summary>
        /// Nota libre asociada al registro de peso.
        /// </summary>
        public string Nota { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del registro de peso.
        /// </summary>
        public RegistroPeso()
        {
        }
    }
}
