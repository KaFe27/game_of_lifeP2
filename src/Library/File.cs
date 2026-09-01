using System.IO;
//Leer el archivo de texto y devolver la matriz de booleanos inicial
namespace Ucu.Poo.GameOfLife
{
    public class LectorArchivo
    {
        public bool[,] Leer(string ruta)
        {
            string contenido = File.ReadAllText(ruta); //lee todo el archivo de una vez y lo usa en un único string;
            string[] lineas = contenido.Split('\n'); //corta el string en un array, usa un salto de linea como separador;
            bool[,] tablero = new bool[lineas[0].Trim().Length, lineas.Length]; //saca los espacios  y el \r (si tiene);
            for (int y = 0; y < lineas.Length; y++) //tamaño del tablero: se calcula con el largo de la primera linea (ancho) y la cant. de lineas (alto);
            {
                string lineaActual = lineas[y].Trim();
                for (int x = 0; x < lineaActual.Length; x++)
                {
                    if (lineaActual[x] == '1')
                    {
                        tablero[x, y] = true;
                    }
                }
            }
            return tablero;
            // doble for que recorre caracter por caracter: 
            // caracter =  1 -> posicion como viva;
            // caracter = 0 -> queda en false dor defecto;
        }
    }
}