namespace Ucu.Poo.GameOfLife
{
    public class Grilla // guardan estado de las celulas y calcula la siguiente generacion.
    {
        private bool[,] celulas;

        public Grilla(bool[,] celulasIniciales)
        {
            this.celulas = celulasIniciales;
        }

        public int Ancho 
        {
            get { return this.celulas.GetLength(0); }
        }

        public int Alto
        {
            get { return this.celulas.GetLength(1); }
        }
        // Ancho y Alto son propiedades de lectura:
        // consultan tamaño de la matriz (GetLength);
        public bool EstaViva(int x, int y) //forma de consultar el tablero para las otras clases
        {
            return this.celulas[x, y];
        }

        public void SiguienteGeneracion() //nueva generacion
        {
            bool[,] clon = new bool[this.Ancho, this.Alto]; // se crea una grilla  vacia 
            for (int x = 0; x < this.Ancho; x++)
            {
                for (int y = 0; y < this.Alto; y++) //recorre todo la grilla vieja y se cuenta los vecinos vivos de cada uno;
                {
                    int vecinosVivos = this.ContarVecinosVivos(x, y); 
                    if (this.celulas[x, y] && vecinosVivos < 2)
                    {
                        clon[x, y] = false;
                    }
                    else if (this.celulas[x, y] && vecinosVivos > 3)
                    {
                        clon[x, y] = false;
                    }
                    else if (!this.celulas[x, y] && vecinosVivos == 3)
                    {
                        clon[x, y] = true;
                    }
                    else
                    {
                        clon[x, y] = this.celulas[x, y];
                    }
                    // segun los vecinos se decide si una celda queda viva o muerta en la nueva grilla 
                }
            }

            this.celulas = clon; //Cuando termina de recorrer el tablero lo remplaza; 
        }

        private int ContarVecinosVivos(int x, int y)
        {
            int vecinosVivos = 0;
            for (int i = x - 1; i <= x + 1; i++)
            {
                for (int j = y - 1; j <= y + 1; j++)
                {
                    if (i >= 0 && i < this.Ancho && j >= 0 && j < this.Alto && this.celulas[i, j]) //evita salirse de la grilla cuando la celula esta en el borde;
                    {
                        vecinosVivos++;
                    }
                }
            }

            if (this.celulas[x, y]) // para que no se tome a la misma celula como su propia vecina;
            {
                vecinosVivos--;
            }

            return vecinosVivos;
        }
    }
}