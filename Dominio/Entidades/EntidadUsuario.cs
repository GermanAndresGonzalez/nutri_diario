using System;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Clase base de las entidades que pertenecen a un usuario. No existe login:
    /// el usuario se identifica con un Guid anonimo generado por el dispositivo.
    /// </summary>
    public abstract class EntidadUsuario : EntidadBase
    {
        /// <summary>
        /// Identificador anonimo del dispositivo que origino el registro.
        /// </summary>
        public Guid UsuarioId { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la entidad.
        /// </summary>
        public EntidadUsuario()
        {
        }
    }
}
