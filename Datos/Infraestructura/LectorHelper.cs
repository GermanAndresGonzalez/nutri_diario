using System;
using System.Data;
using System.Data.SqlClient;

namespace NutriDiario.Datos.Infraestructura
{
    /// <summary>
    /// Utilidades para leer columnas de un SqlDataReader contemplando los
    /// valores nulos, para convertir enteros en enumeraciones y para crear
    /// parametros de SqlCommand con tipo explicito.
    /// </summary>
    public static class LectorHelper
    {
        /* ------------------------------------------------------------------
           Lectura de columnas
           ------------------------------------------------------------------ */

        /// <summary>
        /// Lee una columna entera no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor entero.</returns>
        public static int LeerInt(SqlDataReader lector, string columna)
        {
            return lector.GetInt32(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna entera que admite nulos.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor entero o null.</returns>
        public static int? LeerIntNulo(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return lector.GetInt32(indice);
        }

        /// <summary>
        /// Lee una columna decimal no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor decimal.</returns>
        public static decimal LeerDecimal(SqlDataReader lector, string columna)
        {
            return lector.GetDecimal(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna decimal que admite nulos.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor decimal o null.</returns>
        public static decimal? LeerDecimalNulo(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return lector.GetDecimal(indice);
        }

        /// <summary>
        /// Lee una columna de texto. Devuelve null cuando la columna es DBNull.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Texto o null.</returns>
        public static string LeerString(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return lector.GetString(indice);
        }

        /// <summary>
        /// Lee una columna booleana no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor booleano.</returns>
        public static bool LeerBool(SqlDataReader lector, string columna)
        {
            return lector.GetBoolean(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna de fecha u hora no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor de fecha y hora.</returns>
        public static DateTime LeerFecha(SqlDataReader lector, string columna)
        {
            return lector.GetDateTime(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna de fecha u hora que admite nulos.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor de fecha y hora o null.</returns>
        public static DateTime? LeerFechaNula(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return lector.GetDateTime(indice);
        }

        /// <summary>
        /// Lee una columna TIME no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Hora del dia.</returns>
        public static TimeSpan LeerHora(SqlDataReader lector, string columna)
        {
            return (TimeSpan)lector.GetValue(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna TIME que admite nulos.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Hora del dia o null.</returns>
        public static TimeSpan? LeerHoraNula(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return (TimeSpan)lector.GetValue(indice);
        }

        /// <summary>
        /// Lee una columna UNIQUEIDENTIFIER no nula.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor Guid.</returns>
        public static Guid LeerGuid(SqlDataReader lector, string columna)
        {
            return lector.GetGuid(lector.GetOrdinal(columna));
        }

        /// <summary>
        /// Lee una columna UNIQUEIDENTIFIER que admite nulos.
        /// </summary>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor Guid o null.</returns>
        public static Guid? LeerGuidNulo(SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            if (lector.IsDBNull(indice))
            {
                return null;
            }

            return lector.GetGuid(indice);
        }

        /// <summary>
        /// Lee una columna INT y la convierte en el valor de la enumeracion indicada.
        /// </summary>
        /// <typeparam name="TEnum">Tipo de enumeracion a devolver.</typeparam>
        /// <param name="lector">Lector posicionado en la fila actual.</param>
        /// <param name="columna">Nombre de la columna.</param>
        /// <returns>Valor de la enumeracion.</returns>
        public static TEnum LeerEnum<TEnum>(SqlDataReader lector, string columna) where TEnum : struct
        {
            int valor = lector.GetInt32(lector.GetOrdinal(columna));
            return (TEnum)Enum.ToObject(typeof(TEnum), valor);
        }

        /* ------------------------------------------------------------------
           Creacion de parametros
           ------------------------------------------------------------------ */

        /// <summary>
        /// Crea un parametro con tipo explicito. Un valor null se envia como DBNull.Value.
        /// </summary>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="valor">Valor a enviar.</param>
        /// <returns>Parametro listo para agregar al comando.</returns>
        public static SqlParameter Parametro(string nombre, SqlDbType tipo, object valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, tipo);
            parametro.Value = ConvertirValor(valor);
            return parametro;
        }

        /// <summary>
        /// Crea un parametro con tipo explicito y tamanio, para los tipos de longitud variable.
        /// </summary>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="tamanio">Tamanio en caracteres.</param>
        /// <param name="valor">Valor a enviar.</param>
        /// <returns>Parametro listo para agregar al comando.</returns>
        public static SqlParameter Parametro(string nombre, SqlDbType tipo, int tamanio, object valor)
        {
            SqlParameter parametro = Parametro(nombre, tipo, valor);
            parametro.Size = tamanio;
            return parametro;
        }

        /// <summary>
        /// Crea un parametro con valor DBNull.Value.
        /// </summary>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <returns>Parametro listo para agregar al comando.</returns>
        public static SqlParameter ParametroNulo(string nombre, SqlDbType tipo)
        {
            SqlParameter parametro = new SqlParameter(nombre, tipo);
            parametro.Value = DBNull.Value;
            return parametro;
        }

        /// <summary>
        /// Crea un parametro con valor DBNull.Value y tamanio, para los tipos de longitud variable.
        /// </summary>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="tamanio">Tamanio en caracteres.</param>
        /// <returns>Parametro listo para agregar al comando.</returns>
        public static SqlParameter ParametroNulo(string nombre, SqlDbType tipo, int tamanio)
        {
            SqlParameter parametro = ParametroNulo(nombre, tipo);
            parametro.Size = tamanio;
            return parametro;
        }

        /// <summary>
        /// Agrega al comando un parametro con tipo explicito.
        /// </summary>
        /// <param name="comando">Comando destino.</param>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="valor">Valor a enviar.</param>
        public static void AgregarParametro(SqlCommand comando, string nombre, SqlDbType tipo, object valor)
        {
            comando.Parameters.Add(Parametro(nombre, tipo, valor));
        }

        /// <summary>
        /// Agrega al comando un parametro con tipo explicito y tamanio.
        /// </summary>
        /// <param name="comando">Comando destino.</param>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="tamanio">Tamanio en caracteres.</param>
        /// <param name="valor">Valor a enviar.</param>
        public static void AgregarParametro(SqlCommand comando, string nombre, SqlDbType tipo, int tamanio, object valor)
        {
            comando.Parameters.Add(Parametro(nombre, tipo, tamanio, valor));
        }

        /// <summary>
        /// Agrega al comando un parametro con valor DBNull.Value.
        /// </summary>
        /// <param name="comando">Comando destino.</param>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        public static void AgregarNulo(SqlCommand comando, string nombre, SqlDbType tipo)
        {
            comando.Parameters.Add(ParametroNulo(nombre, tipo));
        }

        /// <summary>
        /// Agrega al comando un parametro con valor DBNull.Value y tamanio.
        /// </summary>
        /// <param name="comando">Comando destino.</param>
        /// <param name="nombre">Nombre del parametro, con @.</param>
        /// <param name="tipo">Tipo de dato SQL.</param>
        /// <param name="tamanio">Tamanio en caracteres.</param>
        public static void AgregarNulo(SqlCommand comando, string nombre, SqlDbType tipo, int tamanio)
        {
            comando.Parameters.Add(ParametroNulo(nombre, tipo, tamanio));
        }

        /// <summary>
        /// Convierte el valor recibido en un valor apto para SqlParameter:
        /// null pasa a DBNull.Value y las enumeraciones a su valor entero.
        /// </summary>
        private static object ConvertirValor(object valor)
        {
            if (valor == null)
            {
                return DBNull.Value;
            }

            if (valor is Enum)
            {
                return Convert.ToInt32(valor);
            }

            return valor;
        }
    }
}
