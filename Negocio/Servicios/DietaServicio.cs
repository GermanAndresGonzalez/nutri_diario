using System;
using System.Collections.Generic;
using NutriDiario.Datos.Repositorios;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario.Negocio.Servicios
{
    /// <summary>
    /// Servicio de dietas: valida y guarda la dieta con sus hijas, y resuelve
    /// las consultas que necesita la UI.
    /// </summary>
    public class DietaServicio
    {
        private readonly DietaRepositorio dietas;

        /// <summary>
        /// Crea el servicio con el repositorio de dietas.
        /// </summary>
        /// <param name="dietas">Repositorio de dietas.</param>
        public DietaServicio(DietaRepositorio dietas)
        {
            if (dietas == null)
            {
                throw new ArgumentNullException("dietas");
            }

            this.dietas = dietas;
        }

        /// <summary>
        /// Valida la dieta, le asigna el dispositivo y la inserta o actualiza
        /// segun tenga Id.
        /// </summary>
        /// <param name="dieta">Dieta a guardar.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>Identificador de la dieta guardada.</returns>
        public int Guardar(Dieta dieta, Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del dispositivo es obligatorio.", "usuarioId");
            }

            ValidadorDieta.Validar(dieta);
            dieta.UsuarioId = usuarioId;

            if (dieta.Id <= 0)
            {
                return dietas.Insertar(dieta);
            }

            if (!dietas.Actualizar(dieta))
            {
                throw new InvalidOperationException("La dieta no existe o no pertenece a este dispositivo.");
            }

            return dieta.Id;
        }

        /// <summary>
        /// Activa la dieta indicada y desactiva las demas del dispositivo.
        /// </summary>
        /// <param name="id">Identificador de la dieta.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>True si la dieta existe y pertenece al dispositivo.</returns>
        public bool Activar(int id, Guid usuarioId)
        {
            return dietas.Activar(id, usuarioId);
        }

        /// <summary>
        /// Elimina la dieta del dispositivo.
        /// </summary>
        /// <param name="id">Identificador de la dieta.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>True si la dieta existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            return dietas.Eliminar(id, usuarioId);
        }

        /// <summary>
        /// Obtiene una dieta del dispositivo con todas sus hijas.
        /// </summary>
        /// <param name="id">Identificador de la dieta.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>La dieta o null si no existe o es de otro dispositivo.</returns>
        public Dieta ObtenerPorId(int id, Guid usuarioId)
        {
            return dietas.ObtenerPorId(id, usuarioId);
        }

        /// <summary>
        /// Obtiene la dieta activa del dispositivo.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <returns>La dieta activa o null si no hay.</returns>
        public Dieta ObtenerActiva(Guid usuarioId)
        {
            return dietas.ObtenerActiva(usuarioId);
        }

        /// <summary>
        /// Obtiene la dieta vigente del dispositivo en la fecha indicada.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="fecha">Fecha a consultar.</param>
        /// <returns>La dieta vigente o null si ninguna cubre la fecha.</returns>
        public Dieta ObtenerVigente(Guid usuarioId, DateTime fecha)
        {
            return dietas.ObtenerVigente(usuarioId, fecha);
        }

        /// <summary>
        /// Lista las dietas del dispositivo para el historial.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <returns>Lista de dietas (puede estar vacia).</returns>
        public IList<Dieta> Listar(Guid usuarioId)
        {
            return dietas.Listar(usuarioId);
        }
    }
}
