using System;
using System.Collections.Generic;

namespace practica
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            Procedimiento();

            int cant_perso = LeerEntero("Ingrese la cantidad de personas a evaluar: ", 1);

            List <string> nombres = new List<string>();
            List <int> edades = new List<int>();

            for (int i = 0;  i < cant_perso; i++)
            {
                Console.WriteLine($"\nPersona {i + 1}:");
                Console.Write("Nombre: ");
                nombres.Add(Console.ReadLine());
                edades.Add(LeerEntero("Edad: ", 1));
            }
            Resultados(nombres, edades);
        }
        static void Procedimiento()
        {
            Console.WriteLine("Clasificación de edad");
        }
        static int LeerEntero(string mensaje, int minimo)
        {
            int valor;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo)
            {
                Console.WriteLine($"Error inserte un número válido (minimo {minimo})");
                Console.WriteLine(mensaje);
            }
            return valor;
        }
        static string Categoria(int edad)
        {
            return (edad >= 18) ? "Mayor de edad" : "Menor de edad";
        }
        static void Resultados(List<string> nombres, List<int> edades)
        {
            Console.WriteLine("Resultados");
            for (int i = 0; i < nombres.Count; i++)
            {
                string cate = Categoria(edades[i]);
                Console.WriteLine($"{nombres[i]} - {edades[i]} años ({cate})");
            }
        }
    }
}