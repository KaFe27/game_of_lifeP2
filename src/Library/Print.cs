using System;
using System.Text;

namespace Ucu.Poo.GameOfLife
{
    public class Print
    {
        public void Mostrar (Grilla grilla)
        {
            Console.Clear();    // borra todo lo que hay en la terminal antes de dibujar la grilla nueva.
            StringBuilder texto = new StringBuilder ();  //arma todo lo que se quiere imprimir  y después al final lo hace;
            for (int y = 0; y < grilla.Alto; y++)
            {
                for ( int x = 0; x < grilla.Ancho; x++)
                {
                    if (grilla.EstaViva(x, y))
                    {
                        texto.Append("|X|");
                    }
                    else
                    {
                        texto.Append ("___");
                    }
                }
                texto.Append('\n'); // salto de linea para que la siguiente se dibuje abajo;
            }
            //doble for: para completar una fila horizontal antes de saltar de linea; 
            Console.WriteLine(texto.ToString());
        }  
    }
}