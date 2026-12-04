using System;
using System.Configuration;
using System.Data.SqlClient;

namespace NutriDiario.Datos.Infraestructura
{
    /// <summary>
    /// Obtiene las conexiones a la base NutriDiario a partir de la cadena de
    /// conexion configurada en el archivo de configuracion de la aplicacion.
    /// </summary>
    public static class Conexion
    {
        /// <summary>
        /// Nombre de la cadena de conexion tal como esta definida en la
        /// seccion connectionStrings.
        /// </summary>
        public const string NombreCadena = "NutriDiario";

        /// <summary>
        /// Crea una conexion nueva y cerrada a la base NutriDiario.
        /// </summary>
        /// <returns>Conexion lista para abrir.</returns>
        /// <exception cref="InvalidOperationException">
        /// Se lanza si la cadena de conexion no esta definida o esta vacia.
        /// </exception>
        public static SqlConnection Crear()
        {
            ConnectionStringSettings configuracion = ConfigurationManager.ConnectionStrings[NombreCadena];

            if (configuracion == null || string.IsNullOrEmpty(configuracion.ConnectionString))
            {
                throw new InvalidOperationException(
                    "No se encontro la cadena de conexion '" + NombreCadena + "'. " +
                    "Definirla en el archivo connectionStrings.config (ver connectionStrings.example.config).");
            }

            return new SqlConnection(configuracion.ConnectionString);
        }
    }
}
