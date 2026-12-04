namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Opcion simple para llenar listas desplegables (valor entero + texto).
    /// </summary>
    public class Opcion
    {
        /// <summary>
        /// Valor que se guarda en la base.
        /// </summary>
        public int Valor { get; set; }

        /// <summary>
        /// Texto que se muestra al usuario.
        /// </summary>
        public string Texto { get; set; }

        /// <summary>
        /// Inicializa una opcion vacia.
        /// </summary>
        public Opcion()
        {
        }

        /// <summary>
        /// Inicializa una opcion con valor y texto.
        /// </summary>
        /// <param name="valor">Valor entero.</param>
        /// <param name="texto">Texto visible.</param>
        public Opcion(int valor, string texto)
        {
            Valor = valor;
            Texto = texto;
        }
    }
}
