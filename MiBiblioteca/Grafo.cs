using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class Grafo
    {
        public Vertice primero = null;

        public int[,] matriz;

        public Grafo(int cantidad)
        {
            matriz = new int [cantidad, cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write("Valor de vertice creado: ");
                string datos = Console.ReadLine();

                InsertarVertice (datos);
            }
        }

        public void InsertarVertice(string valor)
        {
            Vertice nuevoDato = new Vertice();
            nuevoDato.dato = valor;

            if (primero == null)
            {
                primero = nuevoDato;
            }
            else
            {
                Vertice temp = primero;

                while (temp.siguiente != null)
                {
                    temp = temp.siguiente;
                }
                temp.siguiente = nuevoDato;
            }

        }
        public void MostrarVertice()
        {
            Vertice temp = primero;

            while (temp != null)
            {
                Console.WriteLine($"Vertice: {temp.dato} ");
                temp = temp.siguiente;
            }
        }

        public void LlenarMatriz()
        {
            Random rnd = new Random();

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    //Console.Write($"Ingresa el valor para la posición [{i},{j}]: ");
                    //matriz[i, j] = int.Parse(Console.ReadLine());

                    matriz[i,j] = rnd.Next(0, 2);
                }

            }
        }

        public void MostrarMatriz()
        {
            Console.Write("\t");
            Vertice temp_f = primero;
            while (temp_f != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(temp_f.dato + "\t");
                temp_f = temp_f.siguiente;
            }
            Console.WriteLine();
            Console.ResetColor();

            Vertice temp_C = primero;
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(temp_C.dato + "\t");
                Console.ResetColor();

                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
                temp_C = temp_C.siguiente;
            }

        }

        public void CrearGrafo()
        {
            Vertice origen = primero;

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                Vertice verticeDestino = primero;

                for (int j = 0;j < matriz.GetLength(1);j++)
                {
                    if (matriz[i,j] == 1)
                    {
                        if (origen.arista1 == null)
                        {
                            origen.arista1 = verticeDestino;
                        }
                        else if (origen.arista2 == null)
                        {
                            origen.arista2 = verticeDestino;
                        }
                        else if(origen.arista3 == null)
                        {
                            origen.arista3 = verticeDestino;
                        }
                        else if(origen.arista4 == null)
                        {
                            origen.arista4 = verticeDestino;
                        }
                        else if(origen.arista5 == null)
                        {
                            origen.arista5 = verticeDestino;
                        }
                    }
                    verticeDestino = verticeDestino.siguiente;
                }
                origen = origen.siguiente;

            }
            
        }

        public void RecorrerGrafo(Vertice actual)
        {
            Console.WriteLine($"Vertice actual: {actual.dato}");

            Console.WriteLine("Lista de caminos disponibles [aristas]: ");

            if (actual.arista1 != null) { Console.WriteLine($"Camino 1: {actual.arista1.dato}"); }
            if (actual.arista2 != null) { Console.WriteLine($"Camino 2: {actual.arista2.dato}"); }
            if (actual.arista3 != null) { Console.WriteLine($"Camino 3: {actual.arista3.dato}"); }
            if (actual.arista4 != null) { Console.WriteLine($"Camino 4: {actual.arista4.dato}"); }
            if (actual.arista5 != null) { Console.WriteLine($"Camino 5: {actual.arista5.dato}"); }

            Console.WriteLine(" 0 para salir. ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: if (actual.arista1 != null) { RecorrerGrafo(actual.arista1); } break;
                case 2: if (actual.arista2 != null) { RecorrerGrafo(actual.arista2); } break;
                case 3: if (actual.arista3 != null) { RecorrerGrafo(actual.arista3); } break;
                case 4: if (actual.arista4 != null) { RecorrerGrafo(actual.arista4); } break;
                case 5: if (actual.arista5 != null) { RecorrerGrafo(actual.arista5); } break;
                default: Console.WriteLine("Opcion no valida. "); break;

            }
            Console.ReadKey(); 
        }
    }
}
