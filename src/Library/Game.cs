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
        // el constructor crea una instancia de lectura y print de archivos;
        // LectorArchivo y Print son las unicas clases que necesita Game;
        public void Iniciar(string rutaArchivo) 
        {
            bool[,] celulasIniciales = this.lector.Leer(rutaArchivo); //lee el archivo
            Grilla grilla = new Grilla (celulasIniciales); //crea la grilla con el estado inicial
            
            while(true) // bucle que muestra el tablero actual, calcula la siguiente generacion y espera 300 milisegundos antes de volver a empezar;
            {
                this.impresora.Mostrar(grilla);
                grilla.SiguienteGeneracion();
                Thread.Sleep(300);
            }
        }
    }
}