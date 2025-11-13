using MiBiblioteca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo gf = new Grafo(4);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========================================");
            Console.ResetColor();
            gf.MostrarVertice();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========================================");
            Console.ResetColor();
            gf.LlenarMatriz();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========================================");
            Console.ResetColor();
            gf.MostrarMatriz();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========================================");
            Console.ResetColor();
            gf.CrearGrafo();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========================================");
            Console.ResetColor();
            gf.RecorrerGrafo(gf.primero);
        }
    }
}
