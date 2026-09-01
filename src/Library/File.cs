using System.IO;
//Leer el archivo de texto y devolver la matriz de booleanos inicial
namespace Ucu.Poo.GameOfLife
{
    public class LectorArchivo
    {
        public bool[,] Leer(string ruta)
        {
            string contenido = File.ReadAllText(ruta);
            string [] lineas = contenido.Split('\n');
            bool[,] tablero = new bool[lineas[0].Trim().Length, lineas.Length];
            for (int y = 0; y < lineas.Length; y++)
            {
                string lineaActual = lineas[y].Trim();
                for (int x = 0; x < lineaActual.Length; x++)
                {
                    if (lineaActual[x] == '1')
                    {
                        tablero[x,y] = true;
                    }
                }
            }
            return tablero;
        }
    }
}