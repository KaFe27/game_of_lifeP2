//------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.IO;
using System.Reflection;

namespace Ucu.Poo.GameOfLife
{
    class Program
    {
        static void Main(string[] args)
        {
            string folder = Path.GetDirectoryName
            (Assembly.GetExecutingAssembly().Location);
            string boardPath = Path.Combine(folder, "board.txt");

            Game game = new Game(); //inicializa el juego
            game.Iniciar(boardPath);
            //en program solo inicializamos el juego, el resto es responsabilidad de Game;
            //así se mantiene Program como punto de inicio, sin lógica propia
        }
    }
}
