using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        // LISTA
        List<string> lista = new List<string>();

        lista.Add("Juan");
        lista.Add("Pedro");
        lista.Add("Maria");

        Console.WriteLine("=== LISTA ===");

        foreach (string nombre in lista)
        {
            Console.WriteLine(nombre);
        }


        // PILA
        Stack<string> pila = new Stack<string>();

        pila.Push("Primero");
        pila.Push("Segundo");
        pila.Push("Tercero");

        Console.WriteLine("\n=== PILA ===");
        Console.WriteLine("Sale: " + pila.Pop());


        // COLA
        Queue<string> cola = new Queue<string>();

        cola.Enqueue("Juan");
        cola.Enqueue("Pedro");
        cola.Enqueue("Maria");

        Console.WriteLine("\n=== COLA ===");
        Console.WriteLine("Sale: " + cola.Dequeue());


        // DICCIONARIO
        Dictionary<string, string> diccionario =
            new Dictionary<string, string>();

        diccionario.Add("Nombre", "Juan");
        diccionario.Add("Tipo", "O+");
        diccionario.Add("Edad", "26");

        Console.WriteLine("\n=== DICCIONARIO ===");

        Console.WriteLine("Nombre: " + diccionario["Nombre"]);
        Console.WriteLine("Tipo: " + diccionario["Tipo"]);
        Console.WriteLine("Edad: " + diccionario["Edad"]);


        // ARCHIVO
        string archivo = "datos.txt";

        string informacion =
            "Nombre: " + diccionario["Nombre"] + "\n" +
            "Tipo: " + diccionario["Tipo"] + "\n" +
            "Edad: " + diccionario["Edad"];

        File.WriteAllText(archivo, informacion);

        Console.WriteLine("\n=== ARCHIVO ===");
        Console.WriteLine("Los datos se guardaron en datos.txt");

        Console.WriteLine("\nPresiona una tecla para terminar...");
        Console.ReadKey();
    }
}
 