using System.Threading;

namespace Ucu.Poo.GameOfLife
{
    public class Game
    {
        private readonly LectorArchivo lector;
        private readonly Print impresora;
        public Game()
        {
            this.lector = new LectorArchivo();
            this.impresora = new Print();
        }
        public void Iniciar(string rutaArchivo)
        {
            bool[,] celulasIniciales = this.lector.Leer(rutaArchivo);
            Grilla grilla = new Grilla (celulasIniciales);
            
            while(true)
            {
                this.impresora.Mostrar(grilla);
                grilla.SiguienteGeneracion();
                Thread.Sleep(300);
            }
        }
    }
}