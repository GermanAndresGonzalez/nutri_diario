using System;
using System.Collections.Generic;
using NutriDiario.Datos.Repositorios;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario.Negocio.Servicios
{
    /// <summary>
    /// Servicio de seguimiento: peso, ejercicio y comentario del dia, con
    /// validacion previa y el dispositivo asignado por el servicio.
    /// </summary>
    public class SeguimientoServicio
    {
        private readonly RegistroPesoRepositorio pesos;
        private readonly EjercicioRepositorio ejercicios;
        private readonly ComentarioDiaRepositorio comentarios;

        /// <summary>
        /// Crea el servicio con los repositorios de seguimiento.
        /// </summary>
        /// <param name="pesos">Repositorio de registros de peso.</param>
        /// <param name="ejercicios">Repositorio de ejercicios.</param>
        /// <param name="comentarios">Repositorio de comentarios del dia.</param>
        public SeguimientoServicio(RegistroPesoRepositorio pesos, EjercicioRepositorio ejercicios, ComentarioDiaRepositorio comentarios)
        {
            if (pesos == null || ejercicios == null || comentarios == null)
            {
                throw new ArgumentNullException("dependencias", "Todas las dependencias del servicio son obligatorias.");
            }

            this.pesos = pesos;
            this.ejercicios = ejercicios;
            this.comentarios = comentarios;
        }

        /// <summary>
        /// Valida y registra un peso del dispositivo.
        /// </summary>
        /// <param name="registro">Registro de peso.</param>
        /// <param name="usuarioId">Dispositivo duenio del registro.</param>
        /// <returns>Identificador generado.</returns>
        public int RegistrarPeso(RegistroPeso registro, Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del dispositivo es obligatorio.", "usuarioId");
            }

            ValidadorRegistroPeso.Validar(registro);
            registro.UsuarioId = usuarioId;
            return pesos.Insertar(registro);
        }

        /// <summary>
        /// Lista los pesos del dispositivo en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de registros de peso.</returns>
        public IList<RegistroPeso> ListarPesos(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            return pesos.ListarPorRango(usuarioId, desde, hasta);
        }

        /// <summary>
        /// Valida y registra un ejercicio del dispositivo.
        /// </summary>
        /// <param name="ejercicio">Ejercicio a registrar.</param>
        /// <param name="usuarioId">Dispositivo duenio del ejercicio.</param>
        /// <returns>Identificador generado.</returns>
        public int RegistrarEjercicio(Ejercicio ejercicio, Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del dispositivo es obligatorio.", "usuarioId");
            }

            ValidadorEjercicio.Validar(ejercicio);
            ejercicio.UsuarioId = usuarioId;
            return ejercicios.Insertar(ejercicio);
        }

        /// <summary>
        /// Valida y actualiza un ejercicio del dispositivo.
        /// </summary>
        /// <param name="ejercicio">Ejercicio a actualizar.</param>
        /// <param name="usuarioId">Dispositivo duenio del ejercicio.</param>
        /// <returns>True si el ejercicio existia y pertenecia al dispositivo.</returns>
        public bool ActualizarEjercicio(Ejercicio ejercicio, Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
            {
                return false;
            }

            ValidadorEjercicio.Validar(ejercicio);
            ejercicio.UsuarioId = usuarioId;

            if (!ejercicios.Actualizar(ejercicio))
            {
                throw new InvalidOperationException("El ejercicio no existe o no pertenece a este dispositivo.");
            }

            return true;
        }

        /// <summary>
        /// Elimina un ejercicio del dispositivo.
        /// </summary>
        /// <param name="id">Identificador del ejercicio.</param>
        /// <param name="usuarioId">Dispositivo duenio del ejercicio.</param>
        /// <returns>True si el ejercicio existia y se elimino.</returns>
        public bool EliminarEjercicio(int id, Guid usuarioId)
        {
            return ejercicios.Eliminar(id, usuarioId);
        }

        /// <summary>
        /// Lista los ejercicios del dispositivo en un rango de fechas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de ejercicios ordenada por fecha.</returns>
        public IList<Ejercicio> ListarEjercicios(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            return ejercicios.ListarPorRango(usuarioId, desde, hasta);
        }

        /// <summary>
        /// Valida y guarda el comentario del dia (lo inserta o lo actualiza).
        /// </summary>
        /// <param name="comentario">Comentario a guardar.</param>
        /// <param name="usuarioId">Dispositivo duenio del comentario.</param>
        /// <returns>True si se guardo correctamente.</returns>
        public bool GuardarComentario(ComentarioDia comentario, Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del dispositivo es obligatorio.", "usuarioId");
            }

            ValidadorComentarioDia.Validar(comentario);
            comentario.UsuarioId = usuarioId;
            return comentarios.Guardar(comentario);
        }

        /// <summary>
        /// Obtiene el comentario del dispositivo para una fecha.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="fecha">Dia a consultar.</param>
        /// <returns>El comentario o null si no existe.</returns>
        public ComentarioDia ObtenerComentario(Guid usuarioId, DateTime fecha)
        {
            return comentarios.ObtenerPorFecha(usuarioId, fecha);
        }
    }
}
