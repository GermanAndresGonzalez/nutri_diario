using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Validacion de una comida del diario antes de guardarla.
    /// </summary>
    public static class ValidadorRegistroComida
    {
        /// <summary>
        /// Valida la comida usando la fecha y hora actuales como referencia.
        /// </summary>
        /// <param name="registro">Comida a validar.</param>
        public static void Validar(RegistroComida registro)
        {
            Validar(registro, null);
        }

        /// <summary>
        /// Valida la comida contra la fecha y hora indicadas.
        /// </summary>
        /// <param name="registro">Comida a validar.</param>
        /// <param name="ahora">Momento de referencia; si es null se usa Reloj.Ahora (hora de Argentina).</param>
        public static void Validar(RegistroComida registro, DateTime? ahora)
        {
            List<string> errores = new List<string>();

            if (registro == null)
            {
                errores.Add("La comida es obligatoria.");
                throw new ValidacionException(errores);
            }

            if (registro.Items == null || registro.Items.Count == 0)
            {
                errores.Add("La comida debe tener al menos un alimento.");
            }

            if (registro.Fin.HasValue && registro.Fin.Value < registro.Inicio)
            {
                errores.Add("La hora de fin no puede ser anterior a la hora de inicio.");
            }

            DateTime referencia = ahora.HasValue ? ahora.Value : Reloj.Ahora;

            if (registro.Inicio > referencia.AddMinutes(5))
            {
                errores.Add("La fecha de la comida no puede ser posterior a la actual (tolerancia de 5 minutos).");
            }

            if (registro.Porciones <= 0m)
            {
                errores.Add("Las porciones deben ser mayores a cero.");
            }
            else if (registro.Porciones % 0.5m != 0m)
            {
                errores.Add("Las porciones deben ser múltiplos de 0,5.");
            }

            if (!string.IsNullOrWhiteSpace(registro.Comentarios) && registro.Comentarios.Trim().Length > 1000)
            {
                errores.Add("Los comentarios no pueden superar los 1000 caracteres.");
            }

            if (registro.Items != null)
            {
                int indice = 0;

                foreach (ItemIngerido item in registro.Items)
                {
                    indice++;

                    if (item == null)
                    {
                        errores.Add("El alimento " + indice + " está vacío.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(item.Nombre))
                    {
                        errores.Add("El nombre del alimento " + indice + " es obligatorio.");
                    }
                    else if (item.Nombre.Trim().Length > 100)
                    {
                        errores.Add("El nombre del alimento " + indice + " no puede superar los 100 caracteres.");
                    }

                    if (item.Cantidad <= 0m)
                    {
                        errores.Add("La cantidad del alimento " + indice + " debe ser mayor a cero.");
                    }

                    if (item.Unidad == UnidadCantidad.PorcentajePlato && item.Cantidad > 100m)
                    {
                        errores.Add("El porcentaje del plato del alimento " + indice + " no puede superar 100.");
                    }
                }
            }

            if (errores.Count > 0)
            {
                throw new ValidacionException(errores);
            }
        }
    }
}
