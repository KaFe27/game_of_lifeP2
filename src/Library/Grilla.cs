namespace Ucu.Poo.GameOfLife
{
    public class Grilla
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

        public bool EstaViva(int x, int y)
        {
            return this.celulas[x, y];
        }

        public void SiguienteGeneracion()
        {
            bool[,] clon = new bool[this.Ancho, this.Alto];
            for (int x = 0; x < this.Ancho; x++)
            {
                for (int y = 0; y < this.Alto; y++)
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
                }
            }

            this.celulas = clon;
        }

        private int ContarVecinosVivos(int x, int y)
        {
            int vecinosVivos = 0;
            for (int i = x - 1; i <= x + 1; i++)
            {
                for (int j = y - 1; j <= y + 1; j++)
                {
                    if (i >= 0 && i < this.Ancho && j >= 0 && j < this.Alto && this.celulas[i, j])
                    {
                        vecinosVivos++;
                    }
                }
            }

            if (this.celulas[x, y])
            {
                vecinosVivos--;
            }

            return vecinosVivos;
        }
    }
}