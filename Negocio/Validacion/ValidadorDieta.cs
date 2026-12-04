using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Negocio.Evaluacion;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Validacion de una dieta antes de guardarla. Junta todos los errores y
    /// lanza una ValidacionException.
    /// </summary>
    public static class ValidadorDieta
    {
        /// <summary>
        /// Valida la dieta y sus hijas (protocolos, horarios, reglas y restricciones).
        /// </summary>
        /// <param name="dieta">Dieta a validar.</param>
        public static void Validar(Dieta dieta)
        {
            List<string> errores = new List<string>();

            if (dieta == null)
            {
                errores.Add("La dieta es obligatoria.");
                throw new ValidacionException(errores);
            }

            if (string.IsNullOrWhiteSpace(dieta.Nombre))
            {
                errores.Add("El nombre de la dieta es obligatorio.");
            }
            else if (dieta.Nombre.Trim().Length > 100)
            {
                errores.Add("El nombre de la dieta no puede superar los 100 caracteres.");
            }

            if (!string.IsNullOrWhiteSpace(dieta.Nutricionista) && dieta.Nutricionista.Trim().Length > 100)
            {
                errores.Add("El nombre del nutricionista no puede superar los 100 caracteres.");
            }

            if (!string.IsNullOrWhiteSpace(dieta.Observaciones) && dieta.Observaciones.Trim().Length > 1000)
            {
                errores.Add("Las observaciones no pueden superar los 1000 caracteres.");
            }

            if (dieta.FechaFin.HasValue && dieta.FechaFin.Value.Date < dieta.FechaInicio.Date)
            {
                errores.Add("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }

            ValidarReglas(errores, dieta);
            ValidarProtocolos(errores, dieta);
            ValidarRestricciones(errores, dieta);

            if (errores.Count > 0)
            {
                throw new ValidacionException(errores);
            }
        }

        /// <summary>
        /// Valida los porcentajes y tolerancias de las reglas, y que la suma por
        /// tipo de comida (incluidas las reglas generales) no supere 100.
        /// </summary>
        private static void ValidarReglas(List<string> errores, Dieta dieta)
        {
            if (dieta.Reglas == null)
            {
                return;
            }

            decimal sumaGeneral = 0m;

            foreach (ReglaComposicion regla in dieta.Reglas)
            {
                if (regla == null)
                {
                    continue;
                }

                if (regla.PorcentajeObjetivo < 0m || regla.PorcentajeObjetivo > 100m)
                {
                    errores.Add("El porcentaje objetivo de una regla debe estar entre 0 y 100.");
                }

                if (regla.ToleranciaPorcentual < 0m || regla.ToleranciaPorcentual > 100m)
                {
                    errores.Add("La tolerancia de una regla debe estar entre 0 y 100.");
                }

                if (!regla.TipoComida.HasValue)
                {
                    sumaGeneral += regla.PorcentajeObjetivo;
                }
            }

            if (sumaGeneral > 100m)
            {
                errores.Add("La suma de porcentajes de las reglas generales no puede superar 100.");
            }

            Array tipos = Enum.GetValues(typeof(TipoComida));

            foreach (TipoComida tipo in tipos)
            {
                decimal suma = sumaGeneral;

                foreach (ReglaComposicion regla in dieta.Reglas)
                {
                    if (regla != null && regla.TipoComida.HasValue && regla.TipoComida.Value == tipo)
                    {
                        suma += regla.PorcentajeObjetivo;
                    }
                }

                if (suma > 100m)
                {
                    errores.Add("La suma de porcentajes para " + Etiquetas.NombreTipoComida(tipo) + " no puede superar 100.");
                }
            }
        }

        /// <summary>
        /// Valida los protocolos: nombre, ventana del ayuno y horarios fijos.
        /// </summary>
        private static void ValidarProtocolos(List<string> errores, Dieta dieta)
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

                if (string.IsNullOrWhiteSpace(protocolo.Nombre))
                {
                    errores.Add("El nombre del protocolo es obligatorio.");
                }
                else if (protocolo.Nombre.Trim().Length > 100)
                {
                    errores.Add("El nombre del protocolo no puede superar los 100 caracteres.");
                }

                if (protocolo.Tipo == TipoProtocolo.AyunoIntermitente)
                {
                    if (!protocolo.VentanaInicio.HasValue || !protocolo.VentanaFin.HasValue)
                    {
                        errores.Add("El protocolo de ayuno intermitente requiere hora de inicio y de fin de la ventana.");
                    }
                    else if (protocolo.VentanaInicio.Value == protocolo.VentanaFin.Value)
                    {
                        errores.Add("La ventana del ayuno intermitente debe tener horas distintas.");
                    }
                }

                if (protocolo.Tipo == TipoProtocolo.HorariosFijos)
                {
                    if (protocolo.Horarios == null || protocolo.Horarios.Count == 0)
                    {
                        errores.Add("El protocolo de horarios fijos requiere al menos un horario.");
                    }
                    else
                    {
                        foreach (HorarioComida horario in protocolo.Horarios)
                        {
                            if (horario != null && horario.ToleranciaMinutos < 0)
                            {
                                errores.Add("La tolerancia de los horarios no puede ser negativa.");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Valida que cada restriccion tenga los campos que su tipo necesita.
        /// </summary>
        private static void ValidarRestricciones(List<string> errores, Dieta dieta)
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

                if (string.IsNullOrWhiteSpace(restriccion.Descripcion))
                {
                    errores.Add("La descripción de la restricción es obligatoria.");
                }
                else if (restriccion.Descripcion.Trim().Length > 250)
                {
                    errores.Add("La descripción de la restricción no puede superar los 250 caracteres.");
                }

                switch (restriccion.Tipo)
                {
                    case TipoRestriccion.AlimentoProhibido:
                        if (!restriccion.AlimentoId.HasValue && !restriccion.Grupo.HasValue)
                        {
                            errores.Add("La restricción de alimento prohibido debe indicar un alimento o un grupo alimentario.");
                        }

                        break;

                    case TipoRestriccion.AlimentoLimitado:
                        if (!restriccion.AlimentoId.HasValue && !restriccion.Grupo.HasValue)
                        {
                            errores.Add("La restricción de alimento limitado debe indicar un alimento o un grupo alimentario.");
                        }

                        break;

                    case TipoRestriccion.PreparacionNoPermitida:
                        if (!restriccion.Preparacion.HasValue)
                        {
                            errores.Add("La restricción de preparación no permitida debe indicar la preparación.");
                        }

                        break;

                    case TipoRestriccion.Horario:
                        if (!restriccion.HoraDesde.HasValue || !restriccion.HoraHasta.HasValue)
                        {
                            errores.Add("La restricción de horario debe indicar la hora desde y la hora hasta.");
                        }

                        break;

                    case TipoRestriccion.FrecuenciaMaximaSemanal:
                        if (!restriccion.MaximoPorSemana.HasValue || restriccion.MaximoPorSemana.Value <= 0)
                        {
                            errores.Add("La frecuencia máxima semanal debe ser mayor a cero.");
                        }

                        if (!restriccion.AlimentoId.HasValue && !restriccion.Grupo.HasValue)
                        {
                            errores.Add("La restricción de frecuencia máxima debe indicar un alimento o un grupo alimentario.");
                        }

                        break;
                }
            }
        }
    }
}