using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Evaluacion
{
    /// <summary>
    /// Casos de prueba del motor de evaluacion. Se pueden ejecutar sin base de
    /// datos: arman los objetos en memoria y devuelven un texto con OK o FALLA
    /// por caso.
    /// </summary>
    public static class CasosDePrueba
    {
        /// <summary>
        /// Ejecuta todos los casos del motor.
        /// </summary>
        /// <returns>Texto con el resultado de cada caso.</returns>
        public static string Ejecutar()
        {
            List<string> lineas = new List<string>();
            int fallas = 0;
            MotorEvaluacion motor = new MotorEvaluacion();

            Verificar(lineas, ref fallas, "Ventana 20:00-04:00: comida a la 01:00 da Cumple",
                CasoVentanaAyuno(motor, new TimeSpan(1, 0, 0)));

            Verificar(lineas, ref fallas, "Ventana 20:00-04:00: comida a las 12:00 da NoCumple",
                CasoVentanaAyuno(motor, new TimeSpan(12, 0, 0)));

            Verificar(lineas, ref fallas, "Regla verdura 50 % ± 10 (Visual): 45 % da Cumple",
                CasoReglaComposicion(motor, 45m) == ResultadoCumplimiento.Cumple);

            Verificar(lineas, ref fallas, "Regla verdura 50 % ± 10 (Visual): 35 % da Parcial",
                CasoReglaComposicion(motor, 35m) == ResultadoCumplimiento.Parcial);

            Verificar(lineas, ref fallas, "Regla verdura 50 % ± 10 (Visual): 20 % da NoCumple",
                CasoReglaComposicion(motor, 20m) == ResultadoCumplimiento.NoCumple);

            Verificar(lineas, ref fallas, "Alimento prohibido presente deja la comida en NoCumple",
                CasoAlimentoProhibido(motor));

            Verificar(lineas, ref fallas, "Frecuencia maxima 2 por semana con 3 consumos da NoCumple",
                CasoFrecuenciaSemanal(motor));

            Verificar(lineas, ref fallas, "Ayuno 16:8 con ultima comida 20:00 y primera 12:30: 16,5 h y Cumple",
                CasoAyuno(motor));

            Verificar(lineas, ref fallas, "Ayuno con ventana 20:00-04:00 (cruza medianoche): comidas 20:30, 01:00 y 20:30 dan 19 h y Cumple",
                CasoAyunoCruzaMedianoche(motor));

            lineas.Add(fallas == 0 ? "TODOS LOS CASOS OK" : "CASOS CON FALLA: " + fallas);
            return string.Join(Environment.NewLine, lineas.ToArray());
        }

        /// <summary>
        /// Agrega una linea de resultado y acumula las fallas.
        /// </summary>
        private static void Verificar(List<string> lineas, ref int fallas, string nombre, bool ok)
        {
            if (!ok)
            {
                fallas++;
            }

            lineas.Add((ok ? "OK    " : "FALLA ") + nombre);
        }

        /// <summary>
        /// Arma una dieta con un protocolo de ayuno y evalua una comida a la hora indicada.
        /// </summary>
        private static bool CasoVentanaAyuno(MotorEvaluacion motor, TimeSpan horaComida)
        {
            Dieta dieta = new Dieta();

            Protocolo protocolo = new Protocolo();
            protocolo.Id = 1;
            protocolo.Tipo = TipoProtocolo.AyunoIntermitente;
            protocolo.Nombre = "Ayuno 20 a 04";
            protocolo.VentanaInicio = new TimeSpan(20, 0, 0);
            protocolo.VentanaFin = new TimeSpan(4, 0, 0);
            dieta.Protocolos.Add(protocolo);

            RegistroComida comida = new RegistroComida();
            comida.Id = 10;
            comida.TipoComida = TipoComida.Cena;
            comida.Inicio = new DateTime(2026, 12, 2).Add(horaComida);

            EvaluacionComida evaluacion = motor.EvaluarComida(comida, dieta, new List<RegistroComida>(), null);
            EvaluacionRegla detalle = BuscarPorProtocolo(evaluacion, 1);

            if (detalle == null)
            {
                return false;
            }

            if (horaComida == new TimeSpan(1, 0, 0))
            {
                return detalle.Resultado == ResultadoCumplimiento.Cumple;
            }

            return detalle.Resultado == ResultadoCumplimiento.NoCumple &&
                   evaluacion.ResultadoGeneral == ResultadoCumplimiento.NoCumple;
        }

        /// <summary>
        /// Arma una regla de verdura 50 % con tolerancia 10 en modo visual y devuelve el resultado
        /// de la regla para el porcentaje indicado.
        /// </summary>
        private static ResultadoCumplimiento CasoReglaComposicion(MotorEvaluacion motor, decimal porcentajeVerdura)
        {
            Dieta dieta = new Dieta();

            ReglaComposicion regla = new ReglaComposicion();
            regla.Id = 7;
            regla.TipoComida = TipoComida.Almuerzo;
            regla.Grupo = GrupoAlimentario.VerduraVerde;
            regla.PorcentajeObjetivo = 50m;
            regla.ToleranciaPorcentual = 10m;
            regla.Modo = ModoMedicion.Visual;
            dieta.Reglas.Add(regla);

            RegistroComida comida = new RegistroComida();
            comida.Id = 20;
            comida.TipoComida = TipoComida.Almuerzo;
            comida.Inicio = new DateTime(2026, 12, 2, 12, 30, 0);
            comida.Items.Add(CrearItem("Ensalada", GrupoAlimentario.VerduraVerde, UnidadCantidad.PorcentajePlato, porcentajeVerdura));
            comida.Items.Add(CrearItem("Pollo", GrupoAlimentario.Proteina, UnidadCantidad.PorcentajePlato, 100m - porcentajeVerdura));

            EvaluacionComida evaluacion = motor.EvaluarComida(comida, dieta, new List<RegistroComida>(), null);
            EvaluacionRegla detalle = BuscarPorRegla(evaluacion, 7);

            return detalle == null ? ResultadoCumplimiento.NoCumple : detalle.Resultado;
        }

        /// <summary>
        /// Verifica que un alimento prohibido presente deje la comida en NoCumple
        /// aunque la composicion cumpla.
        /// </summary>
        private static bool CasoAlimentoProhibido(MotorEvaluacion motor)
        {
            Dieta dieta = new Dieta();

            ReglaComposicion regla = new ReglaComposicion();
            regla.Id = 7;
            regla.TipoComida = TipoComida.Almuerzo;
            regla.Grupo = GrupoAlimentario.VerduraVerde;
            regla.PorcentajeObjetivo = 50m;
            regla.ToleranciaPorcentual = 10m;
            regla.Modo = ModoMedicion.Visual;
            dieta.Reglas.Add(regla);

            Restriccion restriccion = new Restriccion();
            restriccion.Id = 5;
            restriccion.Tipo = TipoRestriccion.AlimentoProhibido;
            restriccion.Descripcion = "Sin alfajor";
            restriccion.AlimentoId = 99;
            dieta.Restricciones.Add(restriccion);

            Alimento alfajor = new Alimento();
            alfajor.Id = 99;
            alfajor.Nombre = "Alfajor";
            alfajor.Grupo = GrupoAlimentario.Dulce;

            Dictionary<int, Alimento> alimentos = new Dictionary<int, Alimento>();
            alimentos.Add(99, alfajor);

            RegistroComida comida = new RegistroComida();
            comida.Id = 30;
            comida.TipoComida = TipoComida.Almuerzo;
            comida.Inicio = new DateTime(2026, 12, 2, 12, 30, 0);
            comida.Items.Add(CrearItem("Ensalada", GrupoAlimentario.VerduraVerde, UnidadCantidad.PorcentajePlato, 50m));
            comida.Items.Add(CrearItem("Pollo", GrupoAlimentario.Proteina, UnidadCantidad.PorcentajePlato, 50m));
            ItemIngerido itemProhibido = CrearItem("Alfajor", GrupoAlimentario.Dulce, UnidadCantidad.Gramos, 50m);
            itemProhibido.AlimentoId = 99;
            comida.Items.Add(itemProhibido);

            EvaluacionComida evaluacion = motor.EvaluarComida(comida, dieta, new List<RegistroComida>(), alimentos);
            EvaluacionRegla detalleRegla = BuscarPorRegla(evaluacion, 7);
            EvaluacionRegla detalleRestriccion = BuscarPorRestriccion(evaluacion, 5);

            return detalleRegla != null && detalleRegla.Resultado == ResultadoCumplimiento.Cumple &&
                   detalleRestriccion != null && detalleRestriccion.Resultado == ResultadoCumplimiento.NoCumple &&
                   evaluacion.ResultadoGeneral == ResultadoCumplimiento.NoCumple;
        }

        /// <summary>
        /// Verifica la frecuencia maxima semanal con tres comidas que contienen dulces.
        /// </summary>
        private static bool CasoFrecuenciaSemanal(MotorEvaluacion motor)
        {
            Dieta dieta = new Dieta();

            Restriccion restriccion = new Restriccion();
            restriccion.Id = 3;
            restriccion.Tipo = TipoRestriccion.FrecuenciaMaximaSemanal;
            restriccion.Descripcion = "Dulces dos veces por semana";
            restriccion.Grupo = GrupoAlimentario.Dulce;
            restriccion.MaximoPorSemana = 2;
            dieta.Restricciones.Add(restriccion);

            RegistroComida lunes = CrearComidaConDulce(40, new DateTime(2026, 11, 30, 16, 0, 0));
            RegistroComida martes = CrearComidaConDulce(41, new DateTime(2026, 12, 1, 16, 0, 0));
            RegistroComida miercoles = CrearComidaConDulce(42, new DateTime(2026, 12, 2, 16, 0, 0));

            List<RegistroComida> semana = new List<RegistroComida>();
            semana.Add(lunes);
            semana.Add(martes);
            semana.Add(miercoles);

            EvaluacionComida evaluacion = motor.EvaluarComida(miercoles, dieta, semana, null);
            EvaluacionRegla detalle = BuscarPorRestriccion(evaluacion, 3);

            return detalle != null &&
                   detalle.Resultado == ResultadoCumplimiento.NoCumple &&
                   evaluacion.ResultadoGeneral == ResultadoCumplimiento.NoCumple &&
                   detalle.Mensaje.Contains("3 de 2");
        }

        /// <summary>
        /// Verifica el calculo del ayuno de 16 horas con la ultima comida a las 20:00
        /// y la primera del dia a las 12:30.
        /// </summary>
        private static bool CasoAyuno(MotorEvaluacion motor)
        {
            Protocolo protocolo = new Protocolo();
            protocolo.Id = 2;
            protocolo.Tipo = TipoProtocolo.AyunoIntermitente;
            protocolo.Nombre = "Ayuno 16:8";
            protocolo.VentanaInicio = new TimeSpan(12, 0, 0);
            protocolo.VentanaFin = new TimeSpan(20, 0, 0);

            RegistroComida primeraDelDia = new RegistroComida();
            primeraDelDia.Id = 50;
            primeraDelDia.TipoComida = TipoComida.Almuerzo;
            primeraDelDia.Inicio = new DateTime(2026, 12, 2, 12, 30, 0);
            primeraDelDia.Fin = new DateTime(2026, 12, 2, 13, 30, 0);

            List<RegistroComida> comidas = new List<RegistroComida>();
            comidas.Add(primeraDelDia);

            RegistroComida ultimaAnterior = new RegistroComida();
            ultimaAnterior.Id = 49;
            ultimaAnterior.TipoComida = TipoComida.Cena;
            ultimaAnterior.Inicio = new DateTime(2026, 12, 1, 19, 0, 0);
            ultimaAnterior.Fin = new DateTime(2026, 12, 1, 20, 0, 0);

            EvaluacionAyuno evaluacion = motor.EvaluarAyuno(protocolo, new DateTime(2026, 12, 2), comidas, ultimaAnterior);

            return evaluacion.HorasAyunoReales == 16.5m &&
                   evaluacion.HorasAyunoObjetivo == 16m &&
                   evaluacion.VentanaRespetada &&
                   evaluacion.Resultado == ResultadoCumplimiento.Cumple;
        }

        /// <summary>
        /// Crea un item ingerido simple.
        /// </summary>
        private static bool CasoAyunoCruzaMedianoche(MotorEvaluacion motor)
        {
            Protocolo protocolo = new Protocolo();
            protocolo.Id = 3;
            protocolo.Tipo = TipoProtocolo.AyunoIntermitente;
            protocolo.Nombre = "Ayuno 20 a 04";
            protocolo.VentanaInicio = new TimeSpan(20, 0, 0);
            protocolo.VentanaFin = new TimeSpan(4, 0, 0);

            RegistroComida ultimaAnterior = new RegistroComida();
            ultimaAnterior.Id = 60;
            ultimaAnterior.TipoComida = TipoComida.Cena;
            ultimaAnterior.Inicio = new DateTime(2026, 12, 1, 20, 30, 0);

            RegistroComida madrugada = new RegistroComida();
            madrugada.Id = 61;
            madrugada.TipoComida = TipoComida.Colacion;
            madrugada.Inicio = new DateTime(2026, 12, 2, 1, 0, 0);
            madrugada.Fin = new DateTime(2026, 12, 2, 1, 30, 0);

            RegistroComida cena = new RegistroComida();
            cena.Id = 62;
            cena.TipoComida = TipoComida.Cena;
            cena.Inicio = new DateTime(2026, 12, 2, 20, 30, 0);

            List<RegistroComida> comidas = new List<RegistroComida>();
            comidas.Add(madrugada);
            comidas.Add(cena);

            EvaluacionAyuno evaluacion = motor.EvaluarAyuno(protocolo, new DateTime(2026, 12, 2), comidas, ultimaAnterior);

            return evaluacion.HorasAyunoObjetivo == 16m &&
                   evaluacion.HorasAyunoReales == 19m &&
                   evaluacion.VentanaRespetada &&
                   evaluacion.Resultado == ResultadoCumplimiento.Cumple;
        }

        private static ItemIngerido CrearItem(string nombre, GrupoAlimentario grupo, UnidadCantidad unidad, decimal cantidad)
        {
            ItemIngerido item = new ItemIngerido();
            item.Nombre = nombre;
            item.Grupo = grupo;
            item.Preparacion = Preparacion.Crudo;
            item.Unidad = unidad;
            item.Cantidad = cantidad;
            return item;
        }

        /// <summary>
        /// Crea una comida con un item del grupo Dulce.
        /// </summary>
        private static RegistroComida CrearComidaConDulce(int id, DateTime inicio)
        {
            RegistroComida comida = new RegistroComida();
            comida.Id = id;
            comida.TipoComida = TipoComida.Merienda;
            comida.Inicio = inicio;
            comida.Items.Add(CrearItem("Factura", GrupoAlimentario.Dulce, UnidadCantidad.Gramos, 80m));
            return comida;
        }

        /// <summary>
        /// Busca el detalle de una regla de composicion.
        /// </summary>
        private static EvaluacionRegla BuscarPorRegla(EvaluacionComida evaluacion, int reglaId)
        {
            foreach (EvaluacionRegla detalle in evaluacion.Detalles)
            {
                if (detalle.ReglaComposicionId == reglaId)
                {
                    return detalle;
                }
            }

            return null;
        }

        /// <summary>
        /// Busca el detalle de una restriccion.
        /// </summary>
        private static EvaluacionRegla BuscarPorRestriccion(EvaluacionComida evaluacion, int restriccionId)
        {
            foreach (EvaluacionRegla detalle in evaluacion.Detalles)
            {
                if (detalle.RestriccionId == restriccionId)
                {
                    return detalle;
                }
            }

            return null;
        }

        /// <summary>
        /// Busca el detalle de un protocolo.
        /// </summary>
        private static EvaluacionRegla BuscarPorProtocolo(EvaluacionComida evaluacion, int protocoloId)
        {
            foreach (EvaluacionRegla detalle in evaluacion.Detalles)
            {
                if (detalle.ProtocoloId == protocoloId)
                {
                    return detalle;
                }
            }

            return null;
        }
    }
}
