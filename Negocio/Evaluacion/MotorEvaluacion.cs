using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Evaluacion
{
    /// <summary>
    /// Motor de evaluacion del cumplimiento. Es puro: no accede a la base de
    /// datos, no usa DateTime.Now y puede probarse con objetos en memoria.
    /// </summary>
    public class MotorEvaluacion
    {
        /// <summary>
        /// Mensaje general usado cuando la comida no tiene dieta vigente.
        /// </summary>
        public const string MensajeSinDieta = "Sin dieta vigente";

        /// <summary>
        /// Mensaje usado cuando no hay cantidades para medir una regla.
        /// </summary>
        public const string MensajeSinCantidades = "No se cargaron cantidades para medir esta regla";

        /// <summary>
        /// Mensaje usado cuando faltan datos para calcular el ayuno.
        /// </summary>
        public const string MensajeSinDatosAyuno = "Sin datos suficientes para calcular el ayuno";

        private static readonly GrupoAlimentario[] GruposEnOrden = new GrupoAlimentario[]
        {
            GrupoAlimentario.VerduraVerde,
            GrupoAlimentario.Proteina,
            GrupoAlimentario.Almidon,
            GrupoAlimentario.Grasa,
            GrupoAlimentario.Fruta,
            GrupoAlimentario.Lacteo,
            GrupoAlimentario.Dulce,
            GrupoAlimentario.Bebida,
            GrupoAlimentario.BebidaAlcoholica,
            GrupoAlimentario.Otro
        };

        /// <summary>
        /// Evalua una comida contra la dieta y devuelve la evaluacion con su detalle.
        /// </summary>
        /// <param name="registro">Comida registrada.</param>
        /// <param name="dieta">Dieta vigente; si es null devuelve Cumple sin detalles.</param>
        /// <param name="comidasDeLaSemana">Comidas de la semana del registro (lunes a domingo).</param>
        /// <param name="alimentosPorId">Catalogo de alimentos indexado por Id.</param>
        /// <returns>Evaluacion de la comida con sus detalles.</returns>
        public EvaluacionComida EvaluarComida(RegistroComida registro, Dieta dieta, IList<RegistroComida> comidasDeLaSemana, IDictionary<int, Alimento> alimentosPorId)
        {
            string mensajeGeneral;
            return EvaluarComida(registro, dieta, comidasDeLaSemana, alimentosPorId, out mensajeGeneral);
        }

        /// <summary>
        /// Evalua una comida contra la dieta y devuelve la evaluacion con su detalle
        /// y el mensaje general (por ejemplo, cuando no hay dieta vigente).
        /// </summary>
        /// <param name="registro">Comida registrada.</param>
        /// <param name="dieta">Dieta vigente; si es null devuelve Cumple sin detalles.</param>
        /// <param name="comidasDeLaSemana">Comidas de la semana del registro (lunes a domingo).</param>
        /// <param name="alimentosPorId">Catalogo de alimentos indexado por Id.</param>
        /// <param name="mensajeGeneral">Mensaje general de la evaluacion.</param>
        /// <returns>Evaluacion de la comida con sus detalles.</returns>
        public EvaluacionComida EvaluarComida(RegistroComida registro, Dieta dieta, IList<RegistroComida> comidasDeLaSemana, IDictionary<int, Alimento> alimentosPorId, out string mensajeGeneral)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            EvaluacionComida evaluacion = new EvaluacionComida();
            evaluacion.RegistroComidaId = registro.Id;
            mensajeGeneral = string.Empty;

            if (dieta == null)
            {
                evaluacion.ResultadoGeneral = ResultadoCumplimiento.Cumple;
                mensajeGeneral = MensajeSinDieta;
                return evaluacion;
            }

            AgregarDetallesComposicion(evaluacion, registro, dieta);

            bool hayNoCumpleObligatorio = false;

            AgregarDetallesRestricciones(evaluacion, registro, dieta, comidasDeLaSemana, alimentosPorId, ref hayNoCumpleObligatorio);
            AgregarDetallesProtocolos(evaluacion, registro, dieta, ref hayNoCumpleObligatorio);

            evaluacion.ResultadoGeneral = CalcularResultadoGeneral(evaluacion.Detalles, hayNoCumpleObligatorio);
            return evaluacion;
        }

        /// <summary>
        /// Evalua el ayuno de un dia: ventana respetada y horas reales de ayuno.
        /// </summary>
        /// <param name="protocolo">Protocolo de ayuno intermitente.</param>
        /// <param name="fecha">Fecha evaluada.</param>
        /// <param name="comidasDelDia">Comidas registradas ese dia.</param>
        /// <param name="ultimaComidaDiaAnterior">Ultima comida del dia anterior (puede ser null).</param>
        /// <remarks>Las horas reales son el mayor intervalo sin comer entre comidas consecutivas.</remarks>
        /// <returns>Evaluacion del ayuno (no se persiste).</returns>
        public EvaluacionAyuno EvaluarAyuno(Protocolo protocolo, DateTime fecha, IList<RegistroComida> comidasDelDia, RegistroComida ultimaComidaDiaAnterior)
        {
            if (protocolo == null)
            {
                throw new ArgumentNullException("protocolo");
            }

            EvaluacionAyuno evaluacion = new EvaluacionAyuno();
            evaluacion.Fecha = fecha.Date;
            evaluacion.ProtocoloId = protocolo.Id;
            evaluacion.HorasAyunoObjetivo = protocolo.HorasAyunoObjetivo ?? 0m;

            bool ventanaDefinida = protocolo.VentanaInicio.HasValue && protocolo.VentanaFin.HasValue;
            bool ventanaRespetada = ventanaDefinida;

            if (ventanaDefinida && comidasDelDia != null)
            {
                TimeSpan inicio = protocolo.VentanaInicio.Value;
                TimeSpan fin = protocolo.VentanaFin.Value;

                foreach (RegistroComida comida in comidasDelDia)
                {
                    if (comida == null)
                    {
                        continue;
                    }

                    if (!EstaEnFranja(comida.Inicio.TimeOfDay, inicio, fin))
                    {
                        ventanaRespetada = false;
                        break;
                    }

                    if (comida.Fin.HasValue && !EstaEnFranja(comida.Fin.Value.TimeOfDay, inicio, fin))
                    {
                        ventanaRespetada = false;
                        break;
                    }
                }
            }

            evaluacion.VentanaRespetada = ventanaRespetada;

            // Horas de ayuno reales: el mayor intervalo sin comer entre comidas
            // consecutivas, desde la ultima comida del dia anterior hasta la ultima
            // del dia. Asi funciona tambien con ventanas que cruzan la medianoche
            // (por ejemplo 20:00 a 04:00, donde la comida de la 01:00 pertenece a
            // la ventana del dia anterior).
            List<RegistroComida> secuencia = new List<RegistroComida>();

            if (ultimaComidaDiaAnterior != null)
            {
                secuencia.Add(ultimaComidaDiaAnterior);
            }

            if (comidasDelDia != null)
            {
                foreach (RegistroComida comida in comidasDelDia)
                {
                    if (comida != null && comida != ultimaComidaDiaAnterior)
                    {
                        secuencia.Add(comida);
                    }
                }
            }

            secuencia.Sort((a, b) => a.Inicio.CompareTo(b.Inicio));

            decimal horasReales = 0m;
            string mensaje = null;

            if (secuencia.Count >= 2)
            {
                for (int i = 1; i < secuencia.Count; i++)
                {
                    RegistroComida anterior = secuencia[i - 1];
                    DateTime finAnterior = anterior.Fin.HasValue ? anterior.Fin.Value : anterior.Inicio;
                    decimal intervalo = (decimal)(secuencia[i].Inicio - finAnterior).TotalHours;

                    if (intervalo > horasReales)
                    {
                        horasReales = intervalo;
                    }
                }

                horasReales = Math.Round(horasReales, 1, MidpointRounding.AwayFromZero);
            }
            else
            {
                mensaje = MensajeSinDatosAyuno;
            }

            evaluacion.HorasAyunoReales = horasReales;

            bool cumpleHoras = horasReales >= evaluacion.HorasAyunoObjetivo;

            if (ventanaRespetada && cumpleHoras)
            {
                evaluacion.Resultado = ResultadoCumplimiento.Cumple;
            }
            else if (ventanaRespetada || cumpleHoras)
            {
                evaluacion.Resultado = ResultadoCumplimiento.Parcial;
            }
            else
            {
                evaluacion.Resultado = ResultadoCumplimiento.NoCumple;
            }

            if (mensaje == null)
            {
                mensaje = "Ayunaste " + Etiquetas.Horas(horasReales) + " h (objetivo " + Etiquetas.Horas(evaluacion.HorasAyunoObjetivo) + " h).";

                if (!ventanaRespetada)
                {
                    mensaje += " La ventana de alimentación no se respetó.";
                }
            }

            evaluacion.Mensaje = mensaje;
            return evaluacion;
        }

        /* ------------------------------------------------------------------
           Reglas de composicion
           ------------------------------------------------------------------ */

        /// <summary>
        /// Agrega el detalle de cada grupo con regla aplicable a la comida.
        /// Si hay una regla general y una especifica para el mismo grupo, gana la especifica.
        /// </summary>
        private static void AgregarDetallesComposicion(EvaluacionComida evaluacion, RegistroComida registro, Dieta dieta)
        {
            if (dieta.Reglas == null)
            {
                return;
            }

            Dictionary<GrupoAlimentario, ReglaComposicion> elegidas = new Dictionary<GrupoAlimentario, ReglaComposicion>();

            foreach (ReglaComposicion regla in dieta.Reglas)
            {
                if (regla == null)
                {
                    continue;
                }

                if (regla.TipoComida.HasValue && regla.TipoComida.Value != registro.TipoComida)
                {
                    continue;
                }

                ReglaComposicion actual;

                if (!elegidas.TryGetValue(regla.Grupo, out actual))
                {
                    elegidas.Add(regla.Grupo, regla);
                    continue;
                }

                if (!actual.TipoComida.HasValue && regla.TipoComida.HasValue)
                {
                    elegidas[regla.Grupo] = regla;
                }
            }

            foreach (GrupoAlimentario grupo in GruposEnOrden)
            {
                ReglaComposicion regla;

                if (elegidas.TryGetValue(grupo, out regla))
                {
                    evaluacion.Detalles.Add(EvaluarReglaComposicion(regla, registro));
                }
            }
        }

        /// <summary>
        /// Evalua una regla de composicion comparando el porcentaje obtenido con el objetivo.
        /// </summary>
        private static EvaluacionRegla EvaluarReglaComposicion(ReglaComposicion regla, RegistroComida registro)
        {
            UnidadCantidad unidad = regla.Modo == ModoMedicion.Visual ? UnidadCantidad.PorcentajePlato : UnidadCantidad.Gramos;

            decimal total = 0m;
            decimal delGrupo = 0m;

            if (registro.Items != null)
            {
                foreach (ItemIngerido item in registro.Items)
                {
                    if (item == null || item.Unidad != unidad)
                    {
                        continue;
                    }

                    total += item.Cantidad;

                    if (item.Grupo == regla.Grupo)
                    {
                        delGrupo += item.Cantidad;
                    }
                }
            }

            EvaluacionRegla detalle = new EvaluacionRegla();
            detalle.Descripcion = "Composición: " + Etiquetas.Grupo(regla.Grupo) + " " +
                Etiquetas.Porcentaje(regla.PorcentajeObjetivo) + " % (±" + Etiquetas.Porcentaje(regla.ToleranciaPorcentual) + ")";
            detalle.ValorEsperado = Etiquetas.Porcentaje(regla.PorcentajeObjetivo) + " % ± " + Etiquetas.Porcentaje(regla.ToleranciaPorcentual);

            if (regla.Id > 0)
            {
                detalle.ReglaComposicionId = regla.Id;
            }

            if (total <= 0m)
            {
                detalle.Resultado = ResultadoCumplimiento.Parcial;
                detalle.ValorObtenido = string.Empty;
                detalle.Mensaje = MensajeSinCantidades;
                return detalle;
            }

            decimal obtenido = delGrupo / total * 100m;
            decimal diferencia = Math.Abs(obtenido - regla.PorcentajeObjetivo);

            if (diferencia <= regla.ToleranciaPorcentual)
            {
                detalle.Resultado = ResultadoCumplimiento.Cumple;
            }
            else if (diferencia <= 2m * regla.ToleranciaPorcentual)
            {
                detalle.Resultado = ResultadoCumplimiento.Parcial;
            }
            else
            {
                detalle.Resultado = ResultadoCumplimiento.NoCumple;
            }

            detalle.ValorObtenido = Etiquetas.PorcentajeEntero(obtenido) + " %";
            detalle.Mensaje = Etiquetas.Grupo(regla.Grupo) + ": " + detalle.ValorObtenido + " del plato, se esperaba " +
                Etiquetas.Porcentaje(regla.PorcentajeObjetivo) + " % (±" + Etiquetas.Porcentaje(regla.ToleranciaPorcentual) + ")";

            return detalle;
        }

        /* ------------------------------------------------------------------
           Restricciones
           ------------------------------------------------------------------ */

        /// <summary>
        /// Agrega el detalle de las restricciones que aplican a la comida.
        /// </summary>
        private static void AgregarDetallesRestricciones(EvaluacionComida evaluacion, RegistroComida registro, Dieta dieta, IList<RegistroComida> comidasDeLaSemana, IDictionary<int, Alimento> alimentosPorId, ref bool hayNoCumple)
        {
            if (dieta.Restricciones == null)
            {
                return;
            }

            foreach (Restriccion restriccion in dieta.Restricciones)
            {
                if (restriccion == null)
                {
                    continue;
                }

                if (restriccion.TipoComida.HasValue && restriccion.TipoComida.Value != registro.TipoComida)
                {
                    continue;
                }

                EvaluacionRegla detalle = EvaluarRestriccion(restriccion, registro, comidasDeLaSemana, alimentosPorId);

                if (detalle == null)
                {
                    continue;
                }

                evaluacion.Detalles.Add(detalle);

                if (detalle.Resultado == ResultadoCumplimiento.NoCumple)
                {
                    hayNoCumple = true;
                }
            }
        }

        /// <summary>
        /// Evalua una restriccion segun su tipo y devuelve el detalle.
        /// </summary>
        private static EvaluacionRegla EvaluarRestriccion(Restriccion restriccion, RegistroComida registro, IList<RegistroComida> comidasDeLaSemana, IDictionary<int, Alimento> alimentosPorId)
        {
            EvaluacionRegla detalle = new EvaluacionRegla();
            detalle.Descripcion = "Restricción: " + (string.IsNullOrWhiteSpace(restriccion.Descripcion) ? restriccion.Tipo.ToString() : restriccion.Descripcion);

            if (restriccion.Id > 0)
            {
                detalle.RestriccionId = restriccion.Id;
            }

            switch (restriccion.Tipo)
            {
                case TipoRestriccion.AlimentoProhibido:
                    {
                        ItemIngerido encontrado = BuscarCoincidencia(registro, restriccion, alimentosPorId);

                        detalle.ValorEsperado = "Sin consumir";
                        detalle.ValorObtenido = encontrado == null ? "No se consumió" : encontrado.Nombre;
                        detalle.Resultado = encontrado == null ? ResultadoCumplimiento.Cumple : ResultadoCumplimiento.NoCumple;
                        detalle.Mensaje = encontrado == null
                            ? "No se consumió el alimento prohibido."
                            : "Se consumió un alimento prohibido: " + encontrado.Nombre + ".";
                        return detalle;
                    }

                case TipoRestriccion.AlimentoLimitado:
                    {
                        ItemIngerido encontrado = BuscarCoincidencia(registro, restriccion, alimentosPorId);

                        detalle.ValorEsperado = "Consumo moderado";
                        detalle.ValorObtenido = encontrado == null ? "No se consumió" : encontrado.Nombre;
                        detalle.Resultado = encontrado == null ? ResultadoCumplimiento.Cumple : ResultadoCumplimiento.Parcial;
                        detalle.Mensaje = encontrado == null
                            ? "No se consumió el alimento limitado."
                            : "Alimento limitado: consumir con moderación";
                        return detalle;
                    }

                case TipoRestriccion.PreparacionNoPermitida:
                    {
                        ItemIngerido encontrado = BuscarPreparacionNoPermitida(registro, restriccion);

                        detalle.ValorEsperado = restriccion.Preparacion.HasValue
                            ? "Sin preparación " + Etiquetas.NombrePreparacion(restriccion.Preparacion.Value)
                            : "Sin preparaciones no permitidas";
                        detalle.ValorObtenido = encontrado == null ? "Sin preparaciones no permitidas" : encontrado.Nombre;
                        detalle.Resultado = encontrado == null ? ResultadoCumplimiento.Cumple : ResultadoCumplimiento.NoCumple;
                        detalle.Mensaje = encontrado == null
                            ? "Sin preparaciones no permitidas."
                            : "Se consumió " + encontrado.Nombre + " " + Etiquetas.NombrePreparacion(restriccion.Preparacion.Value) + ", una preparación no permitida.";
                        return detalle;
                    }

                case TipoRestriccion.Horario:
                    {
                        bool enFranja = false;

                        if (restriccion.HoraDesde.HasValue && restriccion.HoraHasta.HasValue)
                        {
                            enFranja = EstaEnFranja(registro.Inicio.TimeOfDay, restriccion.HoraDesde.Value, restriccion.HoraHasta.Value);
                        }

                        detalle.ValorEsperado = "Fuera de " + RangoHorario(restriccion);
                        detalle.ValorObtenido = Etiquetas.Hora(registro.Inicio.TimeOfDay);
                        detalle.Resultado = enFranja ? ResultadoCumplimiento.NoCumple : ResultadoCumplimiento.Cumple;
                        detalle.Mensaje = enFranja
                            ? "La comida empezó a las " + detalle.ValorObtenido + ", dentro del horario no permitido (" + RangoHorario(restriccion) + ")."
                            : "La comida quedó fuera del horario no permitido.";
                        return detalle;
                    }

                case TipoRestriccion.FrecuenciaMaximaSemanal:
                    {
                        int maximo = restriccion.MaximoPorSemana ?? 0;
                        int consumos = ContarConsumosDeLaSemana(registro, comidasDeLaSemana, restriccion, alimentosPorId);

                        detalle.ValorEsperado = "Máximo " + maximo + " por semana";
                        detalle.ValorObtenido = consumos == 1 ? "1 consumo" : consumos + " consumos";
                        detalle.Resultado = consumos > maximo ? ResultadoCumplimiento.NoCumple : ResultadoCumplimiento.Cumple;
                        detalle.Mensaje = "Llevás " + consumos + " de " + maximo + " esta semana";
                        return detalle;
                    }

                default:
                    return null;
            }
        }

        /// <summary>
        /// Busca un item de la comida que coincida con la restriccion.
        /// </summary>
        private static ItemIngerido BuscarCoincidencia(RegistroComida registro, Restriccion restriccion, IDictionary<int, Alimento> alimentosPorId)
        {
            if (registro == null || registro.Items == null)
            {
                return null;
            }

            foreach (ItemIngerido item in registro.Items)
            {
                if (item == null)
                {
                    continue;
                }

                if (Coincide(item, restriccion, alimentosPorId))
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>
        /// Indica si el item coincide con la restriccion: por alimento, por nombre
        /// del alimento o por grupo alimentario.
        /// </summary>
        private static bool Coincide(ItemIngerido item, Restriccion restriccion, IDictionary<int, Alimento> alimentosPorId)
        {
            if (item == null || restriccion == null)
            {
                return false;
            }

            if (restriccion.AlimentoId.HasValue && item.AlimentoId.HasValue && item.AlimentoId.Value == restriccion.AlimentoId.Value)
            {
                return true;
            }

            if (restriccion.AlimentoId.HasValue && alimentosPorId != null)
            {
                Alimento alimento;

                if (alimentosPorId.TryGetValue(restriccion.AlimentoId.Value, out alimento) && alimento != null && !string.IsNullOrEmpty(alimento.Nombre))
                {
                    if (Textos.SonIguales(item.Nombre, alimento.Nombre))
                    {
                        return true;
                    }
                }
            }

            if (restriccion.Grupo.HasValue && item.Grupo == restriccion.Grupo.Value)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Busca un item con la preparacion no permitida (y el grupo, si aplica).
        /// </summary>
        private static ItemIngerido BuscarPreparacionNoPermitida(RegistroComida registro, Restriccion restriccion)
        {
            if (registro.Items == null || !restriccion.Preparacion.HasValue)
            {
                return null;
            }

            foreach (ItemIngerido item in registro.Items)
            {
                if (item == null || item.Preparacion != restriccion.Preparacion.Value)
                {
                    continue;
                }

                if (restriccion.Grupo.HasValue && item.Grupo != restriccion.Grupo.Value)
                {
                    continue;
                }

                return item;
            }

            return null;
        }

        /// <summary>
        /// Cuenta las comidas de la semana (lunes a domingo) con algun item
        /// coincidente, incluyendo la comida evaluada.
        /// </summary>
        private static int ContarConsumosDeLaSemana(RegistroComida registro, IList<RegistroComida> comidasDeLaSemana, Restriccion restriccion, IDictionary<int, Alimento> alimentosPorId)
        {
            DateTime inicioSemana = InicioDeSemana(registro.Inicio);
            DateTime finSemana = inicioSemana.AddDays(7);
            int consumos = 0;

            if (comidasDeLaSemana != null)
            {
                foreach (RegistroComida comida in comidasDeLaSemana)
                {
                    if (comida == null || EsLaMismaComida(comida, registro))
                    {
                        continue;
                    }

                    if (comida.Inicio < inicioSemana || comida.Inicio >= finSemana)
                    {
                        continue;
                    }

                    if (BuscarCoincidencia(comida, restriccion, alimentosPorId) != null)
                    {
                        consumos++;
                    }
                }
            }

            if (BuscarCoincidencia(registro, restriccion, alimentosPorId) != null)
            {
                consumos++;
            }

            return consumos;
        }

        /* ------------------------------------------------------------------
           Protocolos
           ------------------------------------------------------------------ */

        /// <summary>
        /// Agrega el detalle de los protocolos que se evaluan por comida.
        /// </summary>
        private static void AgregarDetallesProtocolos(EvaluacionComida evaluacion, RegistroComida registro, Dieta dieta, ref bool hayNoCumple)
        {
            if (dieta.Protocolos == null)
            {
                return;
            }

            foreach (Protocolo protocolo in dieta.Protocolos)
            {
                if (protocolo == null)
                {
                    continue;
                }

                EvaluacionRegla detalle = null;

                if (protocolo.Tipo == TipoProtocolo.AyunoIntermitente)
                {
                    detalle = EvaluarProtocoloAyuno(protocolo, registro);
                }
                else if (protocolo.Tipo == TipoProtocolo.HorariosFijos)
                {
                    detalle = EvaluarProtocoloHorarios(protocolo, registro);
                }

                if (detalle == null)
                {
                    continue;
                }

                evaluacion.Detalles.Add(detalle);

                if (detalle.Resultado == ResultadoCumplimiento.NoCumple)
                {
                    hayNoCumple = true;
                }
            }
        }

        /// <summary>
        /// Evalua si la comida cae dentro de la ventana de alimentacion del ayuno.
        /// </summary>
        private static EvaluacionRegla EvaluarProtocoloAyuno(Protocolo protocolo, RegistroComida registro)
        {
            EvaluacionRegla detalle = new EvaluacionRegla();
            detalle.Descripcion = "Protocolo de ayuno: " + (string.IsNullOrEmpty(protocolo.Nombre) ? "ventana de alimentación" : protocolo.Nombre);

            if (protocolo.Id > 0)
            {
                detalle.ProtocoloId = protocolo.Id;
            }

            if (!protocolo.VentanaInicio.HasValue || !protocolo.VentanaFin.HasValue)
            {
                detalle.ValorEsperado = "Ventana definida";
                detalle.ValorObtenido = "Sin ventana";
                detalle.Resultado = ResultadoCumplimiento.NoCumple;
                detalle.Mensaje = "El protocolo de ayuno no tiene ventana de alimentación definida.";
                return detalle;
            }

            TimeSpan inicio = protocolo.VentanaInicio.Value;
            TimeSpan fin = protocolo.VentanaFin.Value;

            bool dentroInicio = EstaEnFranja(registro.Inicio.TimeOfDay, inicio, fin);
            bool dentroFin = !registro.Fin.HasValue || EstaEnFranja(registro.Fin.Value.TimeOfDay, inicio, fin);
            bool dentro = dentroInicio && dentroFin;

            detalle.ValorEsperado = "Entre " + Etiquetas.Hora(inicio) + " y " + Etiquetas.Hora(fin);
            detalle.ValorObtenido = registro.Fin.HasValue
                ? Etiquetas.Hora(registro.Inicio.TimeOfDay) + " a " + Etiquetas.Hora(registro.Fin.Value.TimeOfDay)
                : Etiquetas.Hora(registro.Inicio.TimeOfDay);
            detalle.Resultado = dentro ? ResultadoCumplimiento.Cumple : ResultadoCumplimiento.NoCumple;
            detalle.Mensaje = dentro
                ? "La comida quedó dentro de la ventana de alimentación."
                : "La comida quedó fuera de la ventana de alimentación (entre " + Etiquetas.Hora(inicio) + " y " + Etiquetas.Hora(fin) + ").";

            return detalle;
        }

        /// <summary>
        /// Evalua la diferencia entre la hora de la comida y el horario fijo previsto.
        /// </summary>
        private static EvaluacionRegla EvaluarProtocoloHorarios(Protocolo protocolo, RegistroComida registro)
        {
            HorarioComida horario = null;

            if (protocolo.Horarios != null)
            {
                foreach (HorarioComida candidato in protocolo.Horarios)
                {
                    if (candidato != null && candidato.TipoComida == registro.TipoComida)
                    {
                        horario = candidato;
                        break;
                    }
                }
            }

            if (horario == null)
            {
                return null;
            }

            double diferencia = Math.Abs((registro.Inicio.TimeOfDay - horario.Hora).TotalMinutes);

            EvaluacionRegla detalle = new EvaluacionRegla();
            detalle.Descripcion = "Horario de " + Etiquetas.NombreTipoComida(registro.TipoComida) + ": " + Etiquetas.Hora(horario.Hora);

            if (protocolo.Id > 0)
            {
                detalle.ProtocoloId = protocolo.Id;
            }

            detalle.ValorEsperado = Etiquetas.Hora(horario.Hora) + " ± " + horario.ToleranciaMinutos + " min";
            detalle.ValorObtenido = Etiquetas.Hora(registro.Inicio.TimeOfDay);

            if (diferencia <= horario.ToleranciaMinutos)
            {
                detalle.Resultado = ResultadoCumplimiento.Cumple;
            }
            else if (diferencia <= 2 * horario.ToleranciaMinutos)
            {
                detalle.Resultado = ResultadoCumplimiento.Parcial;
            }
            else
            {
                detalle.Resultado = ResultadoCumplimiento.NoCumple;
            }

            detalle.Mensaje = "Comida a las " + detalle.ValorObtenido + ", horario previsto " + Etiquetas.Hora(horario.Hora) +
                " (±" + horario.ToleranciaMinutos + " min).";

            return detalle;
        }

        /* ------------------------------------------------------------------
           Auxiliares
           ------------------------------------------------------------------ */

        /// <summary>
        /// Calcula el resultado general de la comida.
        /// </summary>
        private static ResultadoCumplimiento CalcularResultadoGeneral(IList<EvaluacionRegla> detalles, bool hayNoCumpleObligatorio)
        {
            if (hayNoCumpleObligatorio)
            {
                return ResultadoCumplimiento.NoCumple;
            }

            if (detalles != null)
            {
                foreach (EvaluacionRegla detalle in detalles)
                {
                    if (detalle != null && detalle.Resultado != ResultadoCumplimiento.Cumple)
                    {
                        return ResultadoCumplimiento.Parcial;
                    }
                }
            }

            return ResultadoCumplimiento.Cumple;
        }

        /// <summary>
        /// Indica si una hora cae dentro de una franja que puede cruzar la medianoche.
        /// </summary>
        private static bool EstaEnFranja(TimeSpan hora, TimeSpan desde, TimeSpan hasta)
        {
            if (desde <= hasta)
            {
                return hora >= desde && hora <= hasta;
            }

            return hora >= desde || hora <= hasta;
        }

        /// <summary>
        /// Devuelve el lunes de la semana de la fecha indicada.
        /// </summary>
        private static DateTime InicioDeSemana(DateTime fecha)
        {
            int desplazamiento = ((int)fecha.DayOfWeek + 6) % 7;
            return fecha.Date.AddDays(-desplazamiento);
        }

        /// <summary>
        /// Indica si dos registros son la misma comida (mismo Id o misma instancia).
        /// </summary>
        private static bool EsLaMismaComida(RegistroComida primera, RegistroComida segunda)
        {
            if (ReferenceEquals(primera, segunda))
            {
                return true;
            }

            return primera.Id > 0 && segunda.Id > 0 && primera.Id == segunda.Id;
        }

        /// <summary>
        /// Devuelve la primera comida del dia por hora de inicio.
        /// </summary>
        private static RegistroComida PrimeraComidaDelDia(IList<RegistroComida> comidasDelDia)
        {
            if (comidasDelDia == null)
            {
                return null;
            }

            RegistroComida primera = null;

            foreach (RegistroComida comida in comidasDelDia)
            {
                if (comida == null)
                {
                    continue;
                }

                if (primera == null || comida.Inicio < primera.Inicio)
                {
                    primera = comida;
                }
            }

            return primera;
        }

        /// <summary>
        /// Devuelve el texto de la franja horaria de una restriccion.
        /// </summary>
        private static string RangoHorario(Restriccion restriccion)
        {
            if (!restriccion.HoraDesde.HasValue || !restriccion.HoraHasta.HasValue)
            {
                return "sin horario definido";
            }

            return Etiquetas.Hora(restriccion.HoraDesde.Value) + " a " + Etiquetas.Hora(restriccion.HoraHasta.Value);
        }
    }
}