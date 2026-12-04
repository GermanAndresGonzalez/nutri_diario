using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NutriDiario.Datos.Infraestructura;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Repositorios
{
    /// <summary>
    /// Acceso a datos del diario alimentario: comidas registradas, sus items y
    /// su evaluacion. Todo se filtra por el dispositivo (UsuarioId) del registro.
    /// </summary>
    public class RegistroComidaRepositorio
    {
        private const string ColumnasRegistro =
            "r.Id, r.FechaCreacion, r.UsuarioId, r.DietaId, r.TipoComida, r.Inicio, r.Fin, r.Porciones, r.Comentarios";

        /// <summary>
        /// Inserta la comida registrada y sus items en una transaccion. Asigna
        /// el Id generado al registro y a cada item.
        /// </summary>
        /// <param name="registro">Registro a insertar, con UsuarioId asignado.</param>
        /// <returns>Identificador generado para el registro.</returns>
        public int Insertar(RegistroComida registro)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            if (registro.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("El registro debe tener un UsuarioId asignado.", "registro");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand comando = new SqlCommand(
                            "INSERT INTO dbo.RegistroComida (FechaCreacion, UsuarioId, DietaId, TipoComida, Inicio, Fin, Porciones, Comentarios) " +
                            "VALUES (@FechaCreacion, @UsuarioId, @DietaId, @TipoComida, @Inicio, @Fin, @Porciones, @Comentarios); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, registro.FechaCreacion);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, registro.UsuarioId);
                            LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, registro.DietaId);
                            LectorHelper.AgregarParametro(comando, "@TipoComida", SqlDbType.Int, registro.TipoComida);
                            LectorHelper.AgregarParametro(comando, "@Inicio", SqlDbType.DateTime2, registro.Inicio);
                            LectorHelper.AgregarParametro(comando, "@Fin", SqlDbType.DateTime2, registro.Fin);
                            LectorHelper.AgregarParametro(comando, "@Porciones", SqlDbType.Decimal, registro.Porciones);
                            LectorHelper.AgregarParametro(comando, "@Comentarios", SqlDbType.NVarChar, 1000, registro.Comentarios);

                            registro.Id = Convert.ToInt32(comando.ExecuteScalar());
                        }

                        InsertarItems(conexion, transaccion, registro);

                        transaccion.Commit();
                    }
                    catch
                    {
                        Revertir(transaccion);
                        throw;
                    }
                }
            }

            return registro.Id;
        }

        /// <summary>
        /// Actualiza la cabecera del registro y reemplaza sus items. Todo se
        /// ejecuta en una transaccion.
        /// </summary>
        /// <param name="registro">Registro a actualizar, con Id y UsuarioId asignados.</param>
        /// <returns>True si el registro existia y pertenecia al dispositivo.</returns>
        public bool Actualizar(RegistroComida registro)
        {
            if (registro == null)
            {
                throw new ArgumentNullException("registro");
            }

            if (registro.UsuarioId == Guid.Empty)
            {
                return false;
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int filas;

                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE dbo.RegistroComida SET DietaId = @DietaId, TipoComida = @TipoComida, Inicio = @Inicio, " +
                            "Fin = @Fin, Porciones = @Porciones, Comentarios = @Comentarios " +
                            "WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, registro.Id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, registro.UsuarioId);
                            LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, registro.DietaId);
                            LectorHelper.AgregarParametro(comando, "@TipoComida", SqlDbType.Int, registro.TipoComida);
                            LectorHelper.AgregarParametro(comando, "@Inicio", SqlDbType.DateTime2, registro.Inicio);
                            LectorHelper.AgregarParametro(comando, "@Fin", SqlDbType.DateTime2, registro.Fin);
                            LectorHelper.AgregarParametro(comando, "@Porciones", SqlDbType.Decimal, registro.Porciones);
                            LectorHelper.AgregarParametro(comando, "@Comentarios", SqlDbType.NVarChar, 1000, registro.Comentarios);

                            filas = comando.ExecuteNonQuery();
                        }

                        if (filas == 0)
                        {
                            Revertir(transaccion);
                            return false;
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "DELETE FROM dbo.ItemIngerido WHERE RegistroComidaId = @Id", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, registro.Id);
                            comando.ExecuteNonQuery();
                        }

                        InsertarItems(conexion, transaccion, registro);

                        transaccion.Commit();
                        return true;
                    }
                    catch
                    {
                        Revertir(transaccion);
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Elimina un registro del dispositivo. La evaluacion y los items se
        /// borran en cascada.
        /// </summary>
        /// <param name="id">Identificador del registro.</param>
        /// <param name="usuarioId">Dispositivo duenio del registro.</param>
        /// <returns>True si el registro existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "DELETE FROM dbo.RegistroComida WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Obtiene un registro del diario con sus items y su evaluacion (con el
        /// detalle de cada regla).
        /// </summary>
        /// <param name="id">Identificador del registro.</param>
        /// <param name="usuarioId">Dispositivo duenio del registro.</param>
        /// <returns>El registro completo o null si no existe o es de otro dispositivo.</returns>
        public RegistroComida ObtenerPorId(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                RegistroComida registro;

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasRegistro + " FROM dbo.RegistroComida AS r " +
                    "WHERE r.Id = @Id AND r.UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        registro = MapearRegistro(lector);
                    }
                }

                CargarItems(conexion, registro);
                CargarEvaluacion(conexion, registro);

                return registro;
            }
        }

        /// <summary>
        /// Lista los registros de un dia con sus items y su evaluacion.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de los registros.</param>
        /// <param name="fecha">Dia a consultar (se usa solo la parte de fecha).</param>
        /// <returns>Lista de registros ordenada por hora de inicio.</returns>
        public IList<RegistroComida> ListarPorFecha(Guid usuarioId, DateTime fecha)
        {
            List<RegistroComida> registros = new List<RegistroComida>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasRegistro + " FROM dbo.RegistroComida AS r " +
                    "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                    "ORDER BY r.Inicio", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, fecha.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, fecha.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            registros.Add(MapearRegistro(lector));
                        }
                    }
                }

                foreach (RegistroComida registro in registros)
                {
                    CargarItems(conexion, registro);
                    CargarEvaluacion(conexion, registro);
                }
            }

            return registros;
        }

        /// <summary>
        /// Lista las cabeceras de los registros del diario en un rango de fechas,
        /// de la mas reciente a la mas antigua. No carga items ni evaluaciones;
        /// se usa para historial y estadisticas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de los registros.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de registros (puede estar vacia).</returns>
        public IList<RegistroComida> ListarPorRango(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<RegistroComida> registros = new List<RegistroComida>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasRegistro + " FROM dbo.RegistroComida AS r " +
                    "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                    "ORDER BY r.Inicio DESC", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            registros.Add(MapearRegistro(lector));
                        }
                    }
                }
            }

            return registros;
        }

        /// <summary>
        /// Lista las cabeceras de los registros de un rango de fechas con sus items
        /// cargados, de la mas reciente a la mas antigua. Se usa para evaluar
        /// restricciones que necesitan los items de la semana.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de los registros.</param>
        /// <param name="desde">Primer dia del rango.</param>
        /// <param name="hasta">Ultimo dia del rango.</param>
        /// <returns>Lista de registros con sus items (puede estar vacia).</returns>
        public IList<RegistroComida> ListarPorRangoConItems(Guid usuarioId, DateTime desde, DateTime hasta)
        {
            List<RegistroComida> registros = new List<RegistroComida>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasRegistro + " FROM dbo.RegistroComida AS r " +
                    "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                    "ORDER BY r.Inicio DESC", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                    LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            registros.Add(MapearRegistro(lector));
                        }
                    }
                }

                CargarItemsDeRango(conexion, registros, usuarioId, desde, hasta);
            }

            return registros;
        }

        /* ------------------------------------------------------------------
           Hijas
           ------------------------------------------------------------------ */

        /// <summary>
        /// Inserta los items del registro.
        /// </summary>
        private static void InsertarItems(SqlConnection conexion, SqlTransaction transaccion, RegistroComida registro)
        {
            if (registro.Items == null)
            {
                return;
            }

            foreach (ItemIngerido item in registro.Items)
            {
                item.RegistroComidaId = registro.Id;

                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.ItemIngerido (FechaCreacion, RegistroComidaId, Nombre, AlimentoId, Grupo, Preparacion, Cantidad, Unidad) " +
                    "VALUES (@FechaCreacion, @RegistroComidaId, @Nombre, @AlimentoId, @Grupo, @Preparacion, @Cantidad, @Unidad); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                {
                    LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, item.FechaCreacion);
                    LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, item.RegistroComidaId);
                    LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, item.Nombre);
                    LectorHelper.AgregarParametro(comando, "@AlimentoId", SqlDbType.Int, item.AlimentoId);
                    LectorHelper.AgregarParametro(comando, "@Grupo", SqlDbType.Int, item.Grupo);
                    LectorHelper.AgregarParametro(comando, "@Preparacion", SqlDbType.Int, item.Preparacion);
                    LectorHelper.AgregarParametro(comando, "@Cantidad", SqlDbType.Decimal, item.Cantidad);
                    LectorHelper.AgregarParametro(comando, "@Unidad", SqlDbType.Int, item.Unidad);

                    item.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Carga los items del registro.
        /// </summary>
        private static void CargarItems(SqlConnection conexion, RegistroComida registro)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT i.Id, i.FechaCreacion, i.RegistroComidaId, i.Nombre, i.AlimentoId, i.Grupo, i.Preparacion, " +
                "i.Cantidad, i.Unidad FROM dbo.ItemIngerido AS i " +
                "WHERE i.RegistroComidaId = @RegistroComidaId ORDER BY i.Id", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, registro.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        registro.Items.Add(MapearItem(lector));
                    }
                }
            }
        }

        /// <summary>
        /// Carga los items de un conjunto de registros en una sola consulta.
        /// </summary>
        private static void CargarItemsDeRango(SqlConnection conexion, IList<RegistroComida> registros, Guid usuarioId, DateTime desde, DateTime hasta)
        {
            if (registros == null || registros.Count == 0)
            {
                return;
            }

            Dictionary<int, RegistroComida> porId = new Dictionary<int, RegistroComida>();

            foreach (RegistroComida registro in registros)
            {
                porId.Add(registro.Id, registro);
            }

            using (SqlCommand comando = new SqlCommand(
                "SELECT i.Id, i.FechaCreacion, i.RegistroComidaId, i.Nombre, i.AlimentoId, i.Grupo, i.Preparacion, " +
                "i.Cantidad, i.Unidad FROM dbo.ItemIngerido AS i " +
                "INNER JOIN dbo.RegistroComida AS r ON r.Id = i.RegistroComidaId " +
                "WHERE r.UsuarioId = @UsuarioId AND r.Inicio >= @Desde AND r.Inicio < DATEADD(DAY, 1, @Hasta) " +
                "ORDER BY i.RegistroComidaId, i.Id", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                LectorHelper.AgregarParametro(comando, "@Desde", SqlDbType.Date, desde.Date);
                LectorHelper.AgregarParametro(comando, "@Hasta", SqlDbType.Date, hasta.Date);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        ItemIngerido item = MapearItem(lector);
                        RegistroComida registro;

                        if (porId.TryGetValue(item.RegistroComidaId, out registro))
                        {
                            registro.Items.Add(item);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Carga la evaluacion del registro y el detalle de sus reglas.
        /// </summary>
        private static void CargarEvaluacion(SqlConnection conexion, RegistroComida registro)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT e.Id, e.FechaCreacion, e.RegistroComidaId, e.ResultadoGeneral, e.FechaEvaluacion " +
                "FROM dbo.EvaluacionComida AS e WHERE e.RegistroComidaId = @RegistroComidaId", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@RegistroComidaId", SqlDbType.Int, registro.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                    {
                        return;
                    }

                    registro.Evaluacion = MapearEvaluacion(lector);
                }
            }

            using (SqlCommand comando = new SqlCommand(
                "SELECT er.Id, er.FechaCreacion, er.EvaluacionComidaId, er.Descripcion, er.Resultado, " +
                "er.ValorEsperado, er.ValorObtenido, er.Mensaje, er.ReglaComposicionId, er.RestriccionId, er.ProtocoloId " +
                "FROM dbo.EvaluacionRegla AS er WHERE er.EvaluacionComidaId = @EvaluacionComidaId ORDER BY er.Id", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@EvaluacionComidaId", SqlDbType.Int, registro.Evaluacion.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        registro.Evaluacion.Detalles.Add(MapearEvaluacionRegla(lector));
                    }
                }
            }
        }

        /// <summary>
        /// Deshace la transaccion si todavia esta activa.
        /// </summary>
        private static void Revertir(SqlTransaction transaccion)
        {
            try
            {
                transaccion.Rollback();
            }
            catch (InvalidOperationException)
            {
                // La transaccion ya estaba confirmada o deshecha: no hay nada que revertir.
            }
        }

        /* ------------------------------------------------------------------
           Mapeo
           ------------------------------------------------------------------ */

        private static RegistroComida MapearRegistro(SqlDataReader lector)
        {
            RegistroComida registro = new RegistroComida();

            registro.Id = LectorHelper.LeerInt(lector, "Id");
            registro.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            registro.UsuarioId = LectorHelper.LeerGuid(lector, "UsuarioId");
            registro.DietaId = LectorHelper.LeerIntNulo(lector, "DietaId");
            registro.TipoComida = LectorHelper.LeerEnum<TipoComida>(lector, "TipoComida");
            registro.Inicio = LectorHelper.LeerFecha(lector, "Inicio");
            registro.Fin = LectorHelper.LeerFechaNula(lector, "Fin");
            registro.Porciones = LectorHelper.LeerDecimal(lector, "Porciones");
            registro.Comentarios = LectorHelper.LeerString(lector, "Comentarios");

            return registro;
        }

        private static ItemIngerido MapearItem(SqlDataReader lector)
        {
            ItemIngerido item = new ItemIngerido();

            item.Id = LectorHelper.LeerInt(lector, "Id");
            item.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            item.RegistroComidaId = LectorHelper.LeerInt(lector, "RegistroComidaId");
            item.Nombre = LectorHelper.LeerString(lector, "Nombre");
            item.AlimentoId = LectorHelper.LeerIntNulo(lector, "AlimentoId");
            item.Grupo = LectorHelper.LeerEnum<GrupoAlimentario>(lector, "Grupo");
            item.Preparacion = LectorHelper.LeerEnum<Preparacion>(lector, "Preparacion");
            item.Cantidad = LectorHelper.LeerDecimal(lector, "Cantidad");
            item.Unidad = LectorHelper.LeerEnum<UnidadCantidad>(lector, "Unidad");

            return item;
        }

        private static EvaluacionComida MapearEvaluacion(SqlDataReader lector)
        {
            EvaluacionComida evaluacion = new EvaluacionComida();

            evaluacion.Id = LectorHelper.LeerInt(lector, "Id");
            evaluacion.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            evaluacion.RegistroComidaId = LectorHelper.LeerInt(lector, "RegistroComidaId");
            evaluacion.ResultadoGeneral = LectorHelper.LeerEnum<ResultadoCumplimiento>(lector, "ResultadoGeneral");
            evaluacion.FechaEvaluacion = LectorHelper.LeerFecha(lector, "FechaEvaluacion");

            return evaluacion;
        }

        private static EvaluacionRegla MapearEvaluacionRegla(SqlDataReader lector)
        {
            EvaluacionRegla detalle = new EvaluacionRegla();

            detalle.Id = LectorHelper.LeerInt(lector, "Id");
            detalle.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            detalle.EvaluacionComidaId = LectorHelper.LeerInt(lector, "EvaluacionComidaId");
            detalle.Descripcion = LectorHelper.LeerString(lector, "Descripcion");
            detalle.Resultado = LectorHelper.LeerEnum<ResultadoCumplimiento>(lector, "Resultado");
            detalle.ValorEsperado = LectorHelper.LeerString(lector, "ValorEsperado");
            detalle.ValorObtenido = LectorHelper.LeerString(lector, "ValorObtenido");
            detalle.Mensaje = LectorHelper.LeerString(lector, "Mensaje");
            detalle.ReglaComposicionId = LectorHelper.LeerIntNulo(lector, "ReglaComposicionId");
            detalle.RestriccionId = LectorHelper.LeerIntNulo(lector, "RestriccionId");
            detalle.ProtocoloId = LectorHelper.LeerIntNulo(lector, "ProtocoloId");

            return detalle;
        }
    }
}
