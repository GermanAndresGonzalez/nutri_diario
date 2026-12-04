using System;
using System.Collections.Generic;
using NutriDiario.Datos.Repositorios;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Negocio.Evaluacion;
using NutriDiario.Negocio.Resultados;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario.Negocio.Servicios
{
    /// <summary>
    /// Servicio del diario alimentario: registra comidas, vincula alimentos del
    /// catalogo, evalua con el motor y arma el resumen del dia.
    /// </summary>
    public class DiarioServicio
    {
        private readonly AlimentoRepositorio alimentos;
        private readonly DietaRepositorio dietas;
        private readonly RegistroComidaRepositorio registros;
        private readonly EvaluacionRepositorio evaluaciones;
        private readonly ComentarioDiaRepositorio comentarios;
        private readonly EjercicioRepositorio ejercicios;
        private readonly MotorEvaluacion motor;

        /// <summary>
        /// Crea el servicio con los repositorios que necesita.
        /// </summary>
        /// <param name="alimentos">Repositorio de alimentos.</param>
        /// <param name="dietas">Repositorio de dietas.</param>
        /// <param name="registros">Repositorio de comidas registradas.</param>
        /// <param name="evaluaciones">Repositorio de evaluaciones.</param>
        /// <param name="comentarios">Repositorio de comentarios del dia.</param>
        /// <param name="ejercicios">Repositorio de ejercicios.</param>
        public DiarioServicio(AlimentoRepositorio alimentos, DietaRepositorio dietas, RegistroComidaRepositorio registros, EvaluacionRepositorio evaluaciones, ComentarioDiaRepositorio comentarios, EjercicioRepositorio ejercicios)
            : this(alimentos, dietas, registros, evaluaciones, comentarios, ejercicios, new MotorEvaluacion())
        {
        }

        /// <summary>
        /// Crea el servicio con los repositorios y el motor de evaluacion indicados.
        /// </summary>
        /// <param name="alimentos">Repositorio de alimentos.</param>
        /// <param name="dietas">Repositorio de dietas.</param>
        /// <param name="registros">Repositorio de comidas registradas.</param>
        /// <param name="evaluaciones">Repositorio de evaluaciones.</param>
        /// <param name="comentarios">Repositorio de comentarios del dia.</param>
        /// <param name="ejercicios">Repositorio de ejercicios.</param>
        /// <param name="motor">Motor de evaluacion.</param>
        public DiarioServicio(AlimentoRepositorio alimentos, DietaRepositorio dietas, RegistroComidaRepositorio registros, EvaluacionRepositorio evaluaciones, ComentarioDiaRepositorio comentarios, EjercicioRepositorio ejercicios, MotorEvaluacion motor)
        {
            if (alimentos == null || dietas == null || registros == null || evaluaciones == null || comentarios == null || ejercicios == null || motor == null)
            {
                throw new ArgumentNullException("Dependencias", "Todas las dependencias del servicio son obligatorias.");
            }

            this.alimentos = alimentos;
            this.dietas = dietas;
            this.registros = registros;
            this.evaluaciones = evaluaciones;
            this.comentarios = comentarios;
            this.ejercicios = ejercicios;
            this.motor = motor;
        }

        /// <summary>
        /// Sugiere el grupo alimentario de un alimento escrito por el usuario,
        /// buscando primero por nombre exacto y despues por coincidencia parcial.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="nombre">Nombre del alimento.</param>
        /// <returns>Sugerencia con grupo y alimento, o null si no se encontro.</returns>
        public SugerenciaAlimento SugerirGrupo(Guid usuarioId, string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return null;
            }

            Alimento exacto = alimentos.ObtenerPorNombreExacto(usuarioId, nombre.Trim());

            if (exacto != null)
            {
                return CrearSugerencia(exacto);
            }

            IList<Alimento> coincidencias = alimentos.BuscarPorNombre(usuarioId, nombre.Trim());

            if (coincidencias == null || coincidencias.Count == 0)
            {
                return null;
            }

            return CrearSugerencia(coincidencias[0]);
        }

        /// <summary>
        /// Lista el catalogo completo de alimentos del dispositivo (precargados y propios).
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <returns>Lista de alimentos ordenada por nombre.</returns>
        public IList<Alimento> ListarAlimentos(Guid usuarioId)
        {
            return alimentos.Listar(usuarioId);
        }

        /// <summary>
        /// Busca alimentos del catalogo para autocompletar el nombre de un item.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="texto">Texto a buscar.</param>
        /// <returns>Hasta diez coincidencias (puede estar vacia).</returns>
        public IList<Alimento> BuscarAlimentos(Guid usuarioId, string texto)
        {
            return alimentos.BuscarPorNombre(usuarioId, texto);
        }

        /// <summary>
        /// Registra una comida: valida, vincula alimentos, guarda y evalua.
        /// </summary>
        /// <param name="registro">Comida a registrar.</param>
        /// <param name="usuarioId">Dispositivo duenio de la comida.</param>
        /// <returns>La comida guardada con su evaluacion.</returns>
        public RegistroComida RegistrarComida(RegistroComida registro, Guid usuarioId)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            registro.UsuarioId = usuarioId;
            ValidadorRegistroComida.Validar(registro);

            Dieta dieta = dietas.ObtenerVigente(usuarioId, registro.Inicio);
            registro.DietaId = dieta == null ? (int?)null : dieta.Id;

            VincularAlimentos(registro, usuarioId);
            registros.Insertar(registro);
            Evaluar(registro, dieta, usuarioId);

            return registro;
        }

        /// <summary>
        /// Actualiza una comida del diario: valida, reemplaza sus items, guarda
        /// y vuelve a evaluar.
        /// </summary>
        /// <param name="registro">Comida a actualizar.</param>
        /// <param name="usuarioId">Dispositivo duenio de la comida.</param>
        /// <returns>La comida guardada con su evaluacion.</returns>
        public RegistroComida ActualizarComida(RegistroComida registro, Guid usuarioId)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            registro.UsuarioId = usuarioId;
            ValidadorRegistroComida.Validar(registro);

            Dieta dieta = dietas.ObtenerVigente(usuarioId, registro.Inicio);
            registro.DietaId = dieta == null ? (int?)null : dieta.Id;

            VincularAlimentos(registro, usuarioId);

            if (!registros.Actualizar(registro))
            {
                throw new InvalidOperationException("La comida no existe o no pertenece a este dispositivo.");
            }

            Evaluar(registro, dieta, usuarioId);
            return registro;
        }

        /// <summary>
        /// Vuelve a evaluar una comida ya guardada.
        /// </summary>
        /// <param name="id">Identificador de la comida.</param>
        /// <param name="usuarioId">Dispositivo duenio de la comida.</param>
        /// <returns>La comida con su nueva evaluacion, o null si no existe.</returns>
        public RegistroComida ReevaluarComida(int id, Guid usuarioId)
        {
            RegistroComida registro = registros.ObtenerPorId(id, usuarioId);

            if (registro == null)
            {
                return null;
            }

            Dieta dieta = dietas.ObtenerVigente(usuarioId, registro.Inicio);
            Evaluar(registro, dieta, usuarioId);

            return registro;
        }

        /// <summary>
        /// Elimina una comida del diario.
        /// </summary>
        /// <param name="id">Identificador de la comida.</param>
        /// <param name="usuarioId">Dispositivo duenio de la comida.</param>
        /// <returns>True si la comida existia y se elimino.</returns>
        public bool EliminarComida(int id, Guid usuarioId)
        {
            return registros.Eliminar(id, usuarioId);
        }

        /// <summary>
        /// Arma el resumen del dia para la vista principal.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="fecha">Dia a resumir.</param>
        /// <returns>Resumen con dieta, comidas, ayuno, comentario y ejercicios.</returns>
        public ResumenDia ObtenerDia(Guid usuarioId, DateTime fecha)
        {
            ResumenDia resumen = new ResumenDia();
            resumen.Fecha = fecha.Date;

            Dieta dieta = dietas.ObtenerVigente(usuarioId, fecha);
            resumen.Dieta = dieta;

            foreach (RegistroComida comida in registros.ListarPorFecha(usuarioId, fecha))
            {
                resumen.Comidas.Add(comida);
            }

            resumen.Comentario = comentarios.ObtenerPorFecha(usuarioId, fecha);

            foreach (Ejercicio ejercicio in ejercicios.ListarPorRango(usuarioId, fecha, fecha))
            {
                resumen.Ejercicios.Add(ejercicio);
            }

            if (dieta != null)
            {
                AgruparReglas(resumen, dieta);

                Protocolo ayuno = BuscarProtocoloDeAyuno(dieta);

                if (ayuno != null)
                {
                    resumen.VentanaInicio = ayuno.VentanaInicio;
                    resumen.VentanaFin = ayuno.VentanaFin;

                    RegistroComida ultimaAnterior = UltimaComidaDelDiaAnterior(usuarioId, fecha);
                    resumen.Ayuno = motor.EvaluarAyuno(ayuno, fecha, resumen.Comidas, ultimaAnterior);
                }
            }

            return resumen;
        }

        /// <summary>
        /// Evalua la comida y guarda el resultado.
        /// </summary>
        private void Evaluar(RegistroComida registro, Dieta dieta, Guid usuarioId)
        {
            IList<RegistroComida> semana = CargarSemana(usuarioId, registro.Inicio);
            IDictionary<int, Alimento> catalogo = CargarCatalogo(usuarioId);

            string mensajeGeneral;
            EvaluacionComida evaluacion = motor.EvaluarComida(registro, dieta, semana, catalogo, out mensajeGeneral);

            evaluacion.RegistroComidaId = registro.Id;
            evaluacion.FechaEvaluacion = Reloj.Ahora;

            if (!evaluaciones.Guardar(evaluacion, usuarioId))
            {
                throw new InvalidOperationException("No se pudo guardar la evaluación de la comida.");
            }

            registro.Evaluacion = evaluacion;
        }

        /// <summary>
        /// Vincula los items con el catalogo: si el alimento no existe, lo crea
        /// como alimento propio sin clasificar.
        /// </summary>
        private void VincularAlimentos(RegistroComida registro, Guid usuarioId)
        {
            if (registro.Items == null)
            {
                return;
            }

            foreach (ItemIngerido item in registro.Items)
            {
                if (item == null || item.AlimentoId.HasValue || string.IsNullOrWhiteSpace(item.Nombre))
                {
                    continue;
                }

                Alimento existente = alimentos.ObtenerPorNombreExacto(usuarioId, item.Nombre.Trim());

                if (existente != null)
                {
                    item.AlimentoId = existente.Id;
                    continue;
                }

                Alimento nuevo = new Alimento();
                nuevo.UsuarioId = usuarioId;
                nuevo.Nombre = item.Nombre.Trim();
                nuevo.Grupo = item.Grupo;
                nuevo.Clasificacion = ClasificacionAlimento.SinClasificar;

                alimentos.Insertar(nuevo);
                item.AlimentoId = nuevo.Id;
            }
        }

        /// <summary>
        /// Carga las comidas de la semana (lunes a domingo) con sus items.
        /// </summary>
        private IList<RegistroComida> CargarSemana(Guid usuarioId, DateTime fecha)
        {
            DateTime inicio = InicioDeSemana(fecha);
            return registros.ListarPorRangoConItems(usuarioId, inicio, inicio.AddDays(6));
        }

        /// <summary>
        /// Carga el catalogo de alimentos del dispositivo indexado por Id.
        /// </summary>
        private IDictionary<int, Alimento> CargarCatalogo(Guid usuarioId)
        {
            Dictionary<int, Alimento> catalogo = new Dictionary<int, Alimento>();

            foreach (Alimento alimento in alimentos.Listar(usuarioId))
            {
                if (alimento != null && !catalogo.ContainsKey(alimento.Id))
                {
                    catalogo.Add(alimento.Id, alimento);
                }
            }

            return catalogo;
        }

        /// <summary>
        /// Busca el protocolo de ayuno intermitente de la dieta con ventana definida.
        /// </summary>
        private static Protocolo BuscarProtocoloDeAyuno(Dieta dieta)
        {
            foreach (Protocolo protocolo in dieta.Protocolos)
            {
                if (protocolo != null && protocolo.Tipo == TipoProtocolo.AyunoIntermitente && protocolo.VentanaInicio.HasValue && protocolo.VentanaFin.HasValue)
                {
                    return protocolo;
                }
            }

            return null;
        }

        /// <summary>
        /// Devuelve la ultima comida del dia anterior, o null si no hubo.
        /// </summary>
        private RegistroComida UltimaComidaDelDiaAnterior(Guid usuarioId, DateTime fecha)
        {
            IList<RegistroComida> anteriores = registros.ListarPorFecha(usuarioId, fecha.AddDays(-1));

            if (anteriores == null || anteriores.Count == 0)
            {
                return null;
            }

            return anteriores[anteriores.Count - 1];
        }

        /// <summary>
        /// Agrupa las reglas de la dieta en generales y por tipo de comida.
        /// </summary>
        private static void AgruparReglas(ResumenDia resumen, Dieta dieta)
        {
            List<ReglaComposicion> generales = new List<ReglaComposicion>();

            foreach (ReglaComposicion regla in dieta.Reglas)
            {
                if (regla != null && !regla.TipoComida.HasValue)
                {
                    generales.Add(regla);
                }
            }

            if (generales.Count > 0)
            {
                ReglasTipoComida grupoGeneral = new ReglasTipoComida();
                grupoGeneral.TipoComida = null;
                grupoGeneral.Reglas = generales;
                resumen.Reglas.Add(grupoGeneral);
            }

            Array tipos = Enum.GetValues(typeof(TipoComida));

            foreach (TipoComida tipo in tipos)
            {
                List<ReglaComposicion> especificas = new List<ReglaComposicion>();

                foreach (ReglaComposicion regla in dieta.Reglas)
                {
                    if (regla != null && regla.TipoComida.HasValue && regla.TipoComida.Value == tipo)
                    {
                        especificas.Add(regla);
                    }
                }

                if (especificas.Count > 0)
                {
                    ReglasTipoComida grupo = new ReglasTipoComida();
                    grupo.TipoComida = tipo;
                    grupo.Reglas = especificas;
                    resumen.Reglas.Add(grupo);
                }
            }
        }

        /// <summary>
        /// Crea la sugerencia a partir de un alimento del catalogo.
        /// </summary>
        private static SugerenciaAlimento CrearSugerencia(Alimento alimento)
        {
            SugerenciaAlimento sugerencia = new SugerenciaAlimento();
            sugerencia.Grupo = alimento.Grupo;
            sugerencia.AlimentoId = alimento.Id;
            sugerencia.Nombre = alimento.Nombre;
            return sugerencia;
        }

        /// <summary>
        /// Devuelve el lunes de la semana de la fecha indicada.
        /// </summary>
        private static DateTime InicioDeSemana(DateTime fecha)
        {
            int desplazamiento = ((int)fecha.DayOfWeek + 6) % 7;
            return fecha.Date.AddDays(-desplazamiento);
        }
    }
}