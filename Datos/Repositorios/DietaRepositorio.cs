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
    /// Acceso a datos de las dietas y de sus hijas (protocolos, horarios,
    /// reglas de composicion y restricciones). Todas las operaciones se
    /// filtran por el dispositivo (UsuarioId) para no exponer datos ajenos.
    /// </summary>
    public class DietaRepositorio
    {
        private const string ColumnasDieta =
            "d.Id, d.FechaCreacion, d.UsuarioId, d.Nombre, d.Nutricionista, d.FechaInicio, d.FechaFin, d.Observaciones, d.Activa";

        /// <summary>
        /// Obtiene una dieta del dispositivo junto con sus protocolos (con sus
        /// horarios), reglas de composicion y restricciones.
        /// </summary>
        /// <param name="id">Identificador de la dieta.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>La dieta o null si no existe o pertenece a otro dispositivo.</returns>
        public Dieta ObtenerPorId(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                Dieta dieta;

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasDieta + " FROM dbo.Dieta AS d " +
                    "WHERE d.Id = @Id AND d.UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        dieta = MapearDieta(lector);
                    }
                }

                CargarHijas(conexion, dieta);
                return dieta;
            }
        }

        /// <summary>
        /// Obtiene la dieta marcada como activa del dispositivo.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>La dieta activa o null si no tiene ninguna.</returns>
        public Dieta ObtenerActiva(Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                Dieta dieta;

                using (SqlCommand comando = new SqlCommand(
                    "SELECT TOP 1 " + ColumnasDieta + " FROM dbo.Dieta AS d " +
                    "WHERE d.UsuarioId = @UsuarioId AND d.Activa = 1 ORDER BY d.FechaInicio DESC", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        dieta = MapearDieta(lector);
                    }
                }

                CargarHijas(conexion, dieta);
                return dieta;
            }
        }

        /// <summary>
        /// Obtiene la dieta del dispositivo que esta vigente en la fecha indicada.
        /// Si hay mas de una que cubre la fecha se prioriza la activa y luego la
        /// de inicio mas reciente.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <param name="fecha">Fecha a comprobar.</param>
        /// <returns>La dieta vigente o null si ninguna cubre la fecha.</returns>
        public Dieta ObtenerVigente(Guid usuarioId, DateTime fecha)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                Dieta dieta;

                using (SqlCommand comando = new SqlCommand(
                    "SELECT TOP 1 " + ColumnasDieta + " FROM dbo.Dieta AS d " +
                    "WHERE d.UsuarioId = @UsuarioId AND d.FechaInicio <= @Fecha " +
                    "AND (d.FechaFin IS NULL OR d.FechaFin >= @Fecha) " +
                    "ORDER BY CASE WHEN d.Activa = 1 THEN 0 ELSE 1 END, d.FechaInicio DESC", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Fecha", SqlDbType.Date, fecha.Date);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        dieta = MapearDieta(lector);
                    }
                }

                CargarHijas(conexion, dieta);
                return dieta;
            }
        }

        /// <summary>
        /// Lista las cabeceras de las dietas del dispositivo, de la mas reciente
        /// a la mas antigua. No carga las colecciones hijas.
        /// </summary>
        /// <param name="usuarioId">Dispositivo duenio de las dietas.</param>
        /// <returns>Lista de dietas (puede estar vacia).</returns>
        public IList<Dieta> Listar(Guid usuarioId)
        {
            List<Dieta> dietas = new List<Dieta>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasDieta + " FROM dbo.Dieta AS d " +
                    "WHERE d.UsuarioId = @UsuarioId ORDER BY d.FechaInicio DESC, d.Id DESC", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            dietas.Add(MapearDieta(lector));
                        }
                    }
                }
            }

            return dietas;
        }

        /// <summary>
        /// Inserta la dieta y todas sus hijas en una transaccion. Asigna el Id
        /// generado a la dieta y a cada hija.
        /// </summary>
        /// <param name="dieta">Dieta a insertar, con UsuarioId asignado.</param>
        /// <returns>Identificador generado para la dieta.</returns>
        public int Insertar(Dieta dieta)
        {
            if (dieta == null)
            {
                throw new ArgumentNullException("dieta");
            }

            if (dieta.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("La dieta debe tener un UsuarioId asignado.", "dieta");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        if (dieta.Activa)
                        {
                            DesactivarOtras(conexion, transaccion, dieta.UsuarioId, 0);
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "INSERT INTO dbo.Dieta (FechaCreacion, UsuarioId, Nombre, Nutricionista, FechaInicio, FechaFin, Observaciones, Activa) " +
                            "VALUES (@FechaCreacion, @UsuarioId, @Nombre, @Nutricionista, @FechaInicio, @FechaFin, @Observaciones, @Activa); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                        {
                            AgregarParametrosDieta(comando, dieta);
                            dieta.Id = Convert.ToInt32(comando.ExecuteScalar());
                        }

                        InsertarHijas(conexion, transaccion, dieta);

                        transaccion.Commit();
                    }
                    catch
                    {
                        Revertir(transaccion);
                        throw;
                    }
                }
            }

            return dieta.Id;
        }

        /// <summary>
        /// Actualiza la dieta y reemplaza sus hijas (borra y vuelve a insertar).
        /// Todo se ejecuta en una transaccion.
        /// </summary>
        /// <param name="dieta">Dieta a actualizar, con Id y UsuarioId asignados.</param>
        /// <returns>True si la dieta existia y pertenecia al dispositivo.</returns>
        public bool Actualizar(Dieta dieta)
        {
            if (dieta == null)
            {
                throw new ArgumentNullException("dieta");
            }

            if (dieta.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("La dieta debe tener un UsuarioId asignado.", "dieta");
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int filas;

                        if (dieta.Activa)
                        {
                            DesactivarOtras(conexion, transaccion, dieta.UsuarioId, dieta.Id);
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE dbo.Dieta SET Nombre = @Nombre, Nutricionista = @Nutricionista, FechaInicio = @FechaInicio, " +
                            "FechaFin = @FechaFin, Observaciones = @Observaciones, Activa = @Activa " +
                            "WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, dieta.Id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, dieta.UsuarioId);
                            LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, dieta.Nombre);
                            LectorHelper.AgregarParametro(comando, "@Nutricionista", SqlDbType.NVarChar, 100, dieta.Nutricionista);
                            LectorHelper.AgregarParametro(comando, "@FechaInicio", SqlDbType.Date, dieta.FechaInicio.Date);
                            LectorHelper.AgregarParametro(comando, "@FechaFin", SqlDbType.Date, ValorFecha(dieta.FechaFin));
                            LectorHelper.AgregarParametro(comando, "@Observaciones", SqlDbType.NVarChar, 1000, dieta.Observaciones);
                            LectorHelper.AgregarParametro(comando, "@Activa", SqlDbType.Bit, dieta.Activa);

                            filas = comando.ExecuteNonQuery();
                        }

                        if (filas == 0)
                        {
                            Revertir(transaccion);
                            return false;
                        }

                        DesvincularEvaluaciones(conexion, transaccion, dieta.Id);
                        BorrarHijas(conexion, transaccion, dieta.Id);
                        InsertarHijas(conexion, transaccion, dieta);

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
        /// Marca como activa la dieta indicada y desactiva las demas del mismo
        /// dispositivo, en una sola transaccion.
        /// </summary>
        /// <param name="id">Identificador de la dieta a activar.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>True si la dieta existe y pertenece al dispositivo.</returns>
        public bool Activar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE dbo.Dieta SET Activa = 0 WHERE UsuarioId = @UsuarioId AND Id <> @Id AND Activa = 1", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            comando.ExecuteNonQuery();
                        }

                        int filas;

                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE dbo.Dieta SET Activa = 1 WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            filas = comando.ExecuteNonQuery();
                        }

                        if (filas == 0)
                        {
                            Revertir(transaccion);
                            return false;
                        }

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
        /// Elimina la dieta del dispositivo junto con sus hijas (borrado en
        /// cascada). Antes libera las referencias que impedirian el borrado:
        /// los origenes de las evaluaciones y la dieta de los registros de comida.
        /// </summary>
        /// <param name="id">Identificador de la dieta.</param>
        /// <param name="usuarioId">Dispositivo duenio de la dieta.</param>
        /// <returns>True si la dieta existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        DesvincularEvaluaciones(conexion, transaccion, id);

                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE rc SET rc.DietaId = NULL FROM dbo.RegistroComida AS rc " +
                            "INNER JOIN dbo.Dieta AS d ON d.Id = rc.DietaId " +
                            "WHERE d.Id = @Id AND d.UsuarioId = @UsuarioId AND rc.UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            comando.ExecuteNonQuery();
                        }

                        int filas;

                        using (SqlCommand comando = new SqlCommand(
                            "DELETE FROM dbo.Dieta WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            filas = comando.ExecuteNonQuery();
                        }

                        if (filas == 0)
                        {
                            Revertir(transaccion);
                            return false;
                        }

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

        /* ------------------------------------------------------------------
           Hijas
           ------------------------------------------------------------------ */

        /// <summary>
        /// Carga en la dieta sus protocolos con horarios, reglas y restricciones.
        /// </summary>
        private static void CargarHijas(SqlConnection conexion, Dieta dieta)
        {
            CargarProtocolos(conexion, dieta);
            CargarReglas(conexion, dieta);
            CargarRestricciones(conexion, dieta);
        }

        /// <summary>
        /// Carga los protocolos de la dieta y, para cada uno, sus horarios de comida.
        /// </summary>
        private static void CargarProtocolos(SqlConnection conexion, Dieta dieta)
        {
            Dictionary<int, Protocolo> protocolosPorId = new Dictionary<int, Protocolo>();

            using (SqlCommand comando = new SqlCommand(
                "SELECT p.Id, p.FechaCreacion, p.DietaId, p.Tipo, p.Nombre, p.VentanaInicio, p.VentanaFin " +
                "FROM dbo.Protocolo AS p WHERE p.DietaId = @DietaId ORDER BY p.Id", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dieta.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Protocolo protocolo = MapearProtocolo(lector);
                        dieta.Protocolos.Add(protocolo);
                        protocolosPorId.Add(protocolo.Id, protocolo);
                    }
                }
            }

            using (SqlCommand comando = new SqlCommand(
                "SELECT h.Id, h.FechaCreacion, h.ProtocoloId, h.TipoComida, h.Hora, h.ToleranciaMinutos " +
                "FROM dbo.HorarioComida AS h INNER JOIN dbo.Protocolo AS p ON p.Id = h.ProtocoloId " +
                "WHERE p.DietaId = @DietaId ORDER BY h.ProtocoloId, h.Hora", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dieta.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        HorarioComida horario = MapearHorario(lector);
                        Protocolo protocolo;

                        if (protocolosPorId.TryGetValue(horario.ProtocoloId, out protocolo))
                        {
                            protocolo.Horarios.Add(horario);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Carga las reglas de composicion de la dieta.
        /// </summary>
        private static void CargarReglas(SqlConnection conexion, Dieta dieta)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT r.Id, r.FechaCreacion, r.DietaId, r.TipoComida, r.Grupo, r.PorcentajeObjetivo, " +
                "r.ToleranciaPorcentual, r.Modo FROM dbo.ReglaComposicion AS r " +
                "WHERE r.DietaId = @DietaId ORDER BY r.TipoComida, r.Grupo", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dieta.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        dieta.Reglas.Add(MapearRegla(lector));
                    }
                }
            }
        }

        /// <summary>
        /// Carga las restricciones de la dieta.
        /// </summary>
        private static void CargarRestricciones(SqlConnection conexion, Dieta dieta)
        {
            using (SqlCommand comando = new SqlCommand(
                "SELECT s.Id, s.FechaCreacion, s.DietaId, s.Tipo, s.Descripcion, s.AlimentoId, s.Grupo, " +
                "s.Preparacion, s.TipoComida, s.HoraDesde, s.HoraHasta, s.MaximoPorSemana " +
                "FROM dbo.Restriccion AS s WHERE s.DietaId = @DietaId ORDER BY s.Id", conexion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dieta.Id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        dieta.Restricciones.Add(MapearRestriccion(lector));
                    }
                }
            }
        }

        /// <summary>
        /// Inserta los protocolos, horarios, reglas y restricciones de la dieta.
        /// </summary>
        private static void InsertarHijas(SqlConnection conexion, SqlTransaction transaccion, Dieta dieta)
        {
            if (dieta.Protocolos != null)
            {
                foreach (Protocolo protocolo in dieta.Protocolos)
                {
                    protocolo.DietaId = dieta.Id;

                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO dbo.Protocolo (FechaCreacion, DietaId, Tipo, Nombre, VentanaInicio, VentanaFin) " +
                        "VALUES (@FechaCreacion, @DietaId, @Tipo, @Nombre, @VentanaInicio, @VentanaFin); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                    {
                        LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, protocolo.FechaCreacion);
                        LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, protocolo.DietaId);
                        LectorHelper.AgregarParametro(comando, "@Tipo", SqlDbType.Int, protocolo.Tipo);
                        LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, protocolo.Nombre);
                        LectorHelper.AgregarParametro(comando, "@VentanaInicio", SqlDbType.Time, protocolo.VentanaInicio);
                        LectorHelper.AgregarParametro(comando, "@VentanaFin", SqlDbType.Time, protocolo.VentanaFin);

                        protocolo.Id = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    if (protocolo.Horarios != null)
                    {
                        foreach (HorarioComida horario in protocolo.Horarios)
                        {
                            horario.ProtocoloId = protocolo.Id;

                            using (SqlCommand comando = new SqlCommand(
                                "INSERT INTO dbo.HorarioComida (FechaCreacion, ProtocoloId, TipoComida, Hora, ToleranciaMinutos) " +
                                "VALUES (@FechaCreacion, @ProtocoloId, @TipoComida, @Hora, @ToleranciaMinutos); " +
                                "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                            {
                                LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, horario.FechaCreacion);
                                LectorHelper.AgregarParametro(comando, "@ProtocoloId", SqlDbType.Int, horario.ProtocoloId);
                                LectorHelper.AgregarParametro(comando, "@TipoComida", SqlDbType.Int, horario.TipoComida);
                                LectorHelper.AgregarParametro(comando, "@Hora", SqlDbType.Time, horario.Hora);
                                LectorHelper.AgregarParametro(comando, "@ToleranciaMinutos", SqlDbType.Int, horario.ToleranciaMinutos);

                                horario.Id = Convert.ToInt32(comando.ExecuteScalar());
                            }
                        }
                    }
                }
            }

            if (dieta.Reglas != null)
            {
                foreach (ReglaComposicion regla in dieta.Reglas)
                {
                    regla.DietaId = dieta.Id;

                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO dbo.ReglaComposicion (FechaCreacion, DietaId, TipoComida, Grupo, PorcentajeObjetivo, ToleranciaPorcentual, Modo) " +
                        "VALUES (@FechaCreacion, @DietaId, @TipoComida, @Grupo, @PorcentajeObjetivo, @ToleranciaPorcentual, @Modo); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                    {
                        LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, regla.FechaCreacion);
                        LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, regla.DietaId);
                        LectorHelper.AgregarParametro(comando, "@TipoComida", SqlDbType.Int, ValorEnumTipoComida(regla.TipoComida));
                        LectorHelper.AgregarParametro(comando, "@Grupo", SqlDbType.Int, regla.Grupo);
                        LectorHelper.AgregarParametro(comando, "@PorcentajeObjetivo", SqlDbType.Decimal, regla.PorcentajeObjetivo);
                        LectorHelper.AgregarParametro(comando, "@ToleranciaPorcentual", SqlDbType.Decimal, regla.ToleranciaPorcentual);
                        LectorHelper.AgregarParametro(comando, "@Modo", SqlDbType.Int, regla.Modo);

                        regla.Id = Convert.ToInt32(comando.ExecuteScalar());
                    }
                }
            }

            if (dieta.Restricciones != null)
            {
                foreach (Restriccion restriccion in dieta.Restricciones)
                {
                    restriccion.DietaId = dieta.Id;

                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO dbo.Restriccion (FechaCreacion, DietaId, Tipo, Descripcion, AlimentoId, Grupo, Preparacion, " +
                        "TipoComida, HoraDesde, HoraHasta, MaximoPorSemana) " +
                        "VALUES (@FechaCreacion, @DietaId, @Tipo, @Descripcion, @AlimentoId, @Grupo, @Preparacion, " +
                        "@TipoComida, @HoraDesde, @HoraHasta, @MaximoPorSemana); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                    {
                        LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, restriccion.FechaCreacion);
                        LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, restriccion.DietaId);
                        LectorHelper.AgregarParametro(comando, "@Tipo", SqlDbType.Int, restriccion.Tipo);
                        LectorHelper.AgregarParametro(comando, "@Descripcion", SqlDbType.NVarChar, 250, restriccion.Descripcion);
                        LectorHelper.AgregarParametro(comando, "@AlimentoId", SqlDbType.Int, restriccion.AlimentoId);
                        LectorHelper.AgregarParametro(comando, "@Grupo", SqlDbType.Int, ValorEnumGrupo(restriccion.Grupo));
                        LectorHelper.AgregarParametro(comando, "@Preparacion", SqlDbType.Int, ValorEnumPreparacion(restriccion.Preparacion));
                        LectorHelper.AgregarParametro(comando, "@TipoComida", SqlDbType.Int, ValorEnumTipoComida(restriccion.TipoComida));
                        LectorHelper.AgregarParametro(comando, "@HoraDesde", SqlDbType.Time, restriccion.HoraDesde);
                        LectorHelper.AgregarParametro(comando, "@HoraHasta", SqlDbType.Time, restriccion.HoraHasta);
                        LectorHelper.AgregarParametro(comando, "@MaximoPorSemana", SqlDbType.Int, restriccion.MaximoPorSemana);

                        restriccion.Id = Convert.ToInt32(comando.ExecuteScalar());
                    }
                }
            }
        }

        /// <summary>
        /// Borra los horarios, protocolos, reglas y restricciones de la dieta.
        /// </summary>
        private static void BorrarHijas(SqlConnection conexion, SqlTransaction transaccion, int dietaId)
        {
            using (SqlCommand comando = new SqlCommand(
                "DELETE h FROM dbo.HorarioComida AS h INNER JOIN dbo.Protocolo AS p ON p.Id = h.ProtocoloId WHERE p.DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }

            using (SqlCommand comando = new SqlCommand("DELETE FROM dbo.Protocolo WHERE DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }

            using (SqlCommand comando = new SqlCommand("DELETE FROM dbo.ReglaComposicion WHERE DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }

            using (SqlCommand comando = new SqlCommand("DELETE FROM dbo.Restriccion WHERE DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Pone en NULL el origen de las evaluaciones que apuntan a reglas,
        /// restricciones o protocolos de la dieta. Es necesario para poder
        /// borrar esas hijas: las claves foraneas de EvaluacionRegla usan NO ACTION.
        /// </summary>
        private static void DesvincularEvaluaciones(SqlConnection conexion, SqlTransaction transaccion, int dietaId)
        {
            using (SqlCommand comando = new SqlCommand(
                "UPDATE er SET er.ReglaComposicionId = NULL FROM dbo.EvaluacionRegla AS er " +
                "INNER JOIN dbo.ReglaComposicion AS rc ON rc.Id = er.ReglaComposicionId " +
                "WHERE rc.DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }

            using (SqlCommand comando = new SqlCommand(
                "UPDATE er SET er.RestriccionId = NULL FROM dbo.EvaluacionRegla AS er " +
                "INNER JOIN dbo.Restriccion AS s ON s.Id = er.RestriccionId " +
                "WHERE s.DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }

            using (SqlCommand comando = new SqlCommand(
                "UPDATE er SET er.ProtocoloId = NULL FROM dbo.EvaluacionRegla AS er " +
                "INNER JOIN dbo.Protocolo AS p ON p.Id = er.ProtocoloId " +
                "WHERE p.DietaId = @DietaId", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@DietaId", SqlDbType.Int, dietaId);
                comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Agrega los parametros de la cabecera de la dieta al comando.
        /// </summary>
        private static void AgregarParametrosDieta(SqlCommand comando, Dieta dieta)
        {
            LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, dieta.FechaCreacion);
            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, dieta.UsuarioId);
            LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, dieta.Nombre);
            LectorHelper.AgregarParametro(comando, "@Nutricionista", SqlDbType.NVarChar, 100, dieta.Nutricionista);
            LectorHelper.AgregarParametro(comando, "@FechaInicio", SqlDbType.Date, dieta.FechaInicio.Date);
            LectorHelper.AgregarParametro(comando, "@FechaFin", SqlDbType.Date, ValorFecha(dieta.FechaFin));
            LectorHelper.AgregarParametro(comando, "@Observaciones", SqlDbType.NVarChar, 1000, dieta.Observaciones);
            LectorHelper.AgregarParametro(comando, "@Activa", SqlDbType.Bit, dieta.Activa);
        }

        /// <summary>
        /// Desactiva las dietas activas del dispositivo, salvo la indicada, para
        /// respetar el indice unico de una sola dieta activa por dispositivo.
        /// </summary>
        /// <param name="conexion">Conexion abierta.</param>
        /// <param name="transaccion">Transaccion en curso.</param>
        /// <param name="usuarioId">Dispositivo duenio de las dietas.</param>
        /// <param name="idExcluido">Dieta que no se desactiva (0 al insertar).</param>
        private static void DesactivarOtras(SqlConnection conexion, SqlTransaction transaccion, Guid usuarioId, int idExcluido)
        {
            using (SqlCommand comando = new SqlCommand(
                "UPDATE dbo.Dieta SET Activa = 0 WHERE UsuarioId = @UsuarioId AND Id <> @Id AND Activa = 1", conexion, transaccion))
            {
                LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, idExcluido);
                LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                comando.ExecuteNonQuery();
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

        /// <summary>
        /// Devuelve la parte de fecha para la base o null si no hay valor.
        /// </summary>
        private static object ValorFecha(DateTime? fecha)
        {
            if (!fecha.HasValue)
            {
                return null;
            }

            return fecha.Value.Date;
        }

        /// <summary>
        /// Convierte un enum de tipo de comida opcional en su valor entero.
        /// </summary>
        private static object ValorEnumTipoComida(TipoComida? valor)
        {
            if (!valor.HasValue)
            {
                return null;
            }

            return (int)valor.Value;
        }

        /// <summary>
        /// Convierte un enum de grupo alimentario opcional en su valor entero.
        /// </summary>
        private static object ValorEnumGrupo(GrupoAlimentario? valor)
        {
            if (!valor.HasValue)
            {
                return null;
            }

            return (int)valor.Value;
        }

        /// <summary>
        /// Convierte un enum de preparacion opcional en su valor entero.
        /// </summary>
        private static object ValorEnumPreparacion(Preparacion? valor)
        {
            if (!valor.HasValue)
            {
                return null;
            }

            return (int)valor.Value;
        }

        /* ------------------------------------------------------------------
           Mapeo
           ------------------------------------------------------------------ */

        private static Dieta MapearDieta(SqlDataReader lector)
        {
            Dieta dieta = new Dieta();

            dieta.Id = LectorHelper.LeerInt(lector, "Id");
            dieta.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            dieta.UsuarioId = LectorHelper.LeerGuid(lector, "UsuarioId");
            dieta.Nombre = LectorHelper.LeerString(lector, "Nombre");
            dieta.Nutricionista = LectorHelper.LeerString(lector, "Nutricionista");
            dieta.FechaInicio = LectorHelper.LeerFecha(lector, "FechaInicio");
            dieta.FechaFin = LectorHelper.LeerFechaNula(lector, "FechaFin");
            dieta.Observaciones = LectorHelper.LeerString(lector, "Observaciones");
            dieta.Activa = LectorHelper.LeerBool(lector, "Activa");

            return dieta;
        }

        private static Protocolo MapearProtocolo(SqlDataReader lector)
        {
            Protocolo protocolo = new Protocolo();

            protocolo.Id = LectorHelper.LeerInt(lector, "Id");
            protocolo.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            protocolo.DietaId = LectorHelper.LeerInt(lector, "DietaId");
            protocolo.Tipo = LectorHelper.LeerEnum<TipoProtocolo>(lector, "Tipo");
            protocolo.Nombre = LectorHelper.LeerString(lector, "Nombre");
            protocolo.VentanaInicio = LectorHelper.LeerHoraNula(lector, "VentanaInicio");
            protocolo.VentanaFin = LectorHelper.LeerHoraNula(lector, "VentanaFin");

            return protocolo;
        }

        private static HorarioComida MapearHorario(SqlDataReader lector)
        {
            HorarioComida horario = new HorarioComida();

            horario.Id = LectorHelper.LeerInt(lector, "Id");
            horario.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            horario.ProtocoloId = LectorHelper.LeerInt(lector, "ProtocoloId");
            horario.TipoComida = LectorHelper.LeerEnum<TipoComida>(lector, "TipoComida");
            horario.Hora = LectorHelper.LeerHora(lector, "Hora");
            horario.ToleranciaMinutos = LectorHelper.LeerInt(lector, "ToleranciaMinutos");

            return horario;
        }

        private static ReglaComposicion MapearRegla(SqlDataReader lector)
        {
            ReglaComposicion regla = new ReglaComposicion();

            regla.Id = LectorHelper.LeerInt(lector, "Id");
            regla.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            regla.DietaId = LectorHelper.LeerInt(lector, "DietaId");
            regla.TipoComida = LeerTipoComidaNulo(lector, "TipoComida");
            regla.Grupo = LectorHelper.LeerEnum<GrupoAlimentario>(lector, "Grupo");
            regla.PorcentajeObjetivo = LectorHelper.LeerDecimal(lector, "PorcentajeObjetivo");
            regla.ToleranciaPorcentual = LectorHelper.LeerDecimal(lector, "ToleranciaPorcentual");
            regla.Modo = LectorHelper.LeerEnum<ModoMedicion>(lector, "Modo");

            return regla;
        }

        private static Restriccion MapearRestriccion(SqlDataReader lector)
        {
            Restriccion restriccion = new Restriccion();

            restriccion.Id = LectorHelper.LeerInt(lector, "Id");
            restriccion.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            restriccion.DietaId = LectorHelper.LeerInt(lector, "DietaId");
            restriccion.Tipo = LectorHelper.LeerEnum<TipoRestriccion>(lector, "Tipo");
            restriccion.Descripcion = LectorHelper.LeerString(lector, "Descripcion");
            restriccion.AlimentoId = LectorHelper.LeerIntNulo(lector, "AlimentoId");
            restriccion.Grupo = LeerGrupoNulo(lector, "Grupo");
            restriccion.Preparacion = LeerPreparacionNula(lector, "Preparacion");
            restriccion.TipoComida = LeerTipoComidaNulo(lector, "TipoComida");
            restriccion.HoraDesde = LectorHelper.LeerHoraNula(lector, "HoraDesde");
            restriccion.HoraHasta = LectorHelper.LeerHoraNula(lector, "HoraHasta");
            restriccion.MaximoPorSemana = LectorHelper.LeerIntNulo(lector, "MaximoPorSemana");

            return restriccion;
        }

        private static TipoComida? LeerTipoComidaNulo(SqlDataReader lector, string columna)
        {
            int? valor = LectorHelper.LeerIntNulo(lector, columna);

            if (!valor.HasValue)
            {
                return null;
            }

            return (TipoComida)valor.Value;
        }

        private static GrupoAlimentario? LeerGrupoNulo(SqlDataReader lector, string columna)
        {
            int? valor = LectorHelper.LeerIntNulo(lector, columna);

            if (!valor.HasValue)
            {
                return null;
            }

            return (GrupoAlimentario)valor.Value;
        }

        private static Preparacion? LeerPreparacionNula(SqlDataReader lector, string columna)
        {
            int? valor = LectorHelper.LeerIntNulo(lector, columna);

            if (!valor.HasValue)
            {
                return null;
            }

            return (Preparacion)valor.Value;
        }
    }
}
