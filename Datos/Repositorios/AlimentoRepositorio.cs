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
    /// Acceso a datos del catalogo de alimentos: los precargados del sistema
    /// (UsuarioId NULL) y los propios de cada dispositivo.
    /// </summary>
    public class AlimentoRepositorio
    {
        private const string ColumnasAlimento =
            "a.Id, a.FechaCreacion, a.UsuarioId, a.Nombre, a.Grupo, a.Clasificacion";

        /// <summary>
        /// Lista los alimentos precargados y los propios del dispositivo,
        /// ordenados por nombre.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <returns>Lista de alimentos (puede estar vacia).</returns>
        public IList<Alimento> Listar(Guid usuarioId)
        {
            List<Alimento> alimentos = new List<Alimento>();

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT " + ColumnasAlimento + " FROM dbo.Alimento AS a " +
                    "WHERE a.UsuarioId IS NULL OR a.UsuarioId = @UsuarioId ORDER BY a.Nombre", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            alimentos.Add(MapearAlimento(lector));
                        }
                    }
                }
            }

            return alimentos;
        }

        /// <summary>
        /// Busca hasta diez alimentos por coincidencia parcial de nombre para
        /// sugerir el grupo alimentario. Devuelve primero los alimentos propios
        /// del dispositivo y luego los precargados.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="texto">Texto a buscar dentro del nombre.</param>
        /// <returns>Lista de coincidencias (puede estar vacia).</returns>
        public IList<Alimento> BuscarPorNombre(Guid usuarioId, string texto)
        {
            List<Alimento> alimentos = new List<Alimento>();

            string patron = "%" + (texto == null ? string.Empty : texto.Trim()) + "%";

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT TOP 10 " + ColumnasAlimento + " FROM dbo.Alimento AS a " +
                    "WHERE (a.UsuarioId IS NULL OR a.UsuarioId = @UsuarioId) AND a.Nombre LIKE @Patron " +
                    "ORDER BY CASE WHEN a.UsuarioId = @UsuarioId THEN 0 ELSE 1 END, a.Nombre", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                    LectorHelper.AgregarParametro(comando, "@Patron", SqlDbType.NVarChar, 302, patron);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            alimentos.Add(MapearAlimento(lector));
                        }
                    }
                }
            }

            return alimentos;
        }

        /// <summary>
        /// Busca un alimento por nombre exacto dentro de los precargados y los
        /// propios del dispositivo, priorizando los propios.
        /// </summary>
        /// <param name="usuarioId">Dispositivo consultante.</param>
        /// <param name="nombre">Nombre exacto del alimento.</param>
        /// <returns>El alimento encontrado o null.</returns>
        public Alimento ObtenerPorNombreExacto(Guid usuarioId, string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return null;
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "SELECT TOP 1 " + ColumnasAlimento + " FROM dbo.Alimento AS a " +
                    "WHERE a.Nombre = @Nombre AND (a.UsuarioId IS NULL OR a.UsuarioId = @UsuarioId) " +
                    "ORDER BY CASE WHEN a.UsuarioId = @UsuarioId THEN 0 ELSE 1 END", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, nombre.Trim());
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        return MapearAlimento(lector);
                    }
                }
            }
        }

        /// <summary>
        /// Inserta un alimento propio del dispositivo. La clasificacion se
        /// guarda siempre como SinClasificar, porque el alimento es nuevo.
        /// </summary>
        /// <param name="alimento">Alimento a insertar, con UsuarioId asignado.</param>
        /// <returns>Identificador generado para el alimento.</returns>
        public int Insertar(Alimento alimento)
        {
            if (alimento == null)
            {
                throw new ArgumentNullException("alimento");
            }

            if (alimento.UsuarioId == Guid.Empty)
            {
                throw new ArgumentException("El alimento propio debe tener un UsuarioId asignado.", "alimento");
            }

            alimento.Clasificacion = ClasificacionAlimento.SinClasificar;

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.Alimento (FechaCreacion, UsuarioId, Nombre, Grupo, Clasificacion) " +
                    "VALUES (@FechaCreacion, @UsuarioId, @Nombre, @Grupo, @Clasificacion); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, alimento.FechaCreacion);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, alimento.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, alimento.Nombre);
                    LectorHelper.AgregarParametro(comando, "@Grupo", SqlDbType.Int, alimento.Grupo);
                    LectorHelper.AgregarParametro(comando, "@Clasificacion", SqlDbType.Int, alimento.Clasificacion);

                    alimento.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
            }

            return alimento.Id;
        }

        /// <summary>
        /// Actualiza un alimento propio del dispositivo. No permite modificar
        /// los alimentos precargados ni los de otro dispositivo.
        /// </summary>
        /// <param name="alimento">Alimento a actualizar, con Id y UsuarioId asignados.</param>
        /// <returns>True si el alimento existia y pertenecia al dispositivo.</returns>
        public bool Actualizar(Alimento alimento)
        {
            if (alimento == null)
            {
                throw new ArgumentNullException("alimento");
            }

            if (alimento.UsuarioId == Guid.Empty)
            {
                return false;
            }

            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(
                    "UPDATE dbo.Alimento SET Nombre = @Nombre, Grupo = @Grupo, Clasificacion = @Clasificacion " +
                    "WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion))
                {
                    LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, alimento.Id);
                    LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, alimento.UsuarioId);
                    LectorHelper.AgregarParametro(comando, "@Nombre", SqlDbType.NVarChar, 100, alimento.Nombre);
                    LectorHelper.AgregarParametro(comando, "@Grupo", SqlDbType.Int, alimento.Grupo);
                    LectorHelper.AgregarParametro(comando, "@Clasificacion", SqlDbType.Int, alimento.Clasificacion);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Elimina un alimento propio del dispositivo. Antes desvincula los
        /// items ingeridos y las restricciones que lo referencian, para no
        /// perder el historial ni romper las claves foraneas.
        /// </summary>
        /// <param name="id">Identificador del alimento.</param>
        /// <param name="usuarioId">Dispositivo duenio del alimento.</param>
        /// <returns>True si el alimento existia y se elimino.</returns>
        public bool Eliminar(int id, Guid usuarioId)
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE i SET i.AlimentoId = NULL FROM dbo.ItemIngerido AS i " +
                            "INNER JOIN dbo.RegistroComida AS r ON r.Id = i.RegistroComidaId " +
                            "WHERE i.AlimentoId = @Id AND r.UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "UPDATE s SET s.AlimentoId = NULL FROM dbo.Restriccion AS s " +
                            "INNER JOIN dbo.Dieta AS d ON d.Id = s.DietaId " +
                            "WHERE s.AlimentoId = @Id AND d.UsuarioId = @UsuarioId", conexion, transaccion))
                        {
                            LectorHelper.AgregarParametro(comando, "@Id", SqlDbType.Int, id);
                            LectorHelper.AgregarParametro(comando, "@UsuarioId", SqlDbType.UniqueIdentifier, usuarioId);
                            comando.ExecuteNonQuery();
                        }

                        int filas;

                        using (SqlCommand comando = new SqlCommand(
                            "DELETE FROM dbo.Alimento WHERE Id = @Id AND UsuarioId = @UsuarioId", conexion, transaccion))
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
        /// Construye un alimento a partir de la fila actual del lector.
        /// </summary>
        private static Alimento MapearAlimento(SqlDataReader lector)
        {
            Alimento alimento = new Alimento();

            alimento.Id = LectorHelper.LeerInt(lector, "Id");
            alimento.FechaCreacion = LectorHelper.LeerFecha(lector, "FechaCreacion");
            alimento.UsuarioId = LectorHelper.LeerGuidNulo(lector, "UsuarioId");
            alimento.Nombre = LectorHelper.LeerString(lector, "Nombre");
            alimento.Grupo = LectorHelper.LeerEnum<GrupoAlimentario>(lector, "Grupo");
            alimento.Clasificacion = LectorHelper.LeerEnum<ClasificacionAlimento>(lector, "Clasificacion");

            return alimento;
        }
    }
}
