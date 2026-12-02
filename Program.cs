using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // LISTA (Enemigos activos en la línea temporal actual)
        List<string> enemigosActivos = new List<string>();
        enemigosActivos.Add("Centinela de Patrulla");
        enemigosActivos.Add("Espectro de Grieta");
        enemigosActivos.Add("Autómata del Reloj");

        Console.WriteLine("=== ENEMIGOS ACTIVOS EN LA ZONA ===");
        foreach (string enemigo in enemigosActivos)
        {
            Console.WriteLine("- " + enemigo);
        }
        // PILA (Historial de movimientos de Cronos para deshacer / rebobinar)
        Stack<string> historialMovimientos = new Stack<string>();
        historialMovimientos.Push("Avanzar en Línea Base");
        historialMovimientos.Push("Saltar Grieta Temporal");
        historialMovimientos.Push("Agacharse ante Patrulla");

        Console.WriteLine("\n=== PILA DE MOVIMIENTOS (DESHACER) ===");
        Console.WriteLine("Se deshace el último movimiento de Cronos: " + historialMovimientos.Pop());
        Console.WriteLine("Movimiento ahora en la cima: " + historialMovimientos.Peek());

        // COLA (Oleadas o eventos temporales en orden de llegada)
        Queue<string> eventosTemporales = new Queue<string>();
        eventosTemporales.Enqueue("Oleada 1: Incursión de Centinelas");
        eventosTemporales.Enqueue("Oleada 2: Tormenta de Paradojas");
        eventosTemporales.Enqueue("Oleada 3: Colapso del Péndulo");

        Console.WriteLine("\n=== COLA DE EVENTOS TEMPORALES ===");
        Console.WriteLine("Se activa el siguiente evento: " + eventosTemporales.Dequeue());
        Console.WriteLine("Próximo evento en espera: " + eventosTemporales.Peek());

        // DICCIONARIO (Datos de Cronos y reliquia equipada por clave)
        Dictionary<string, string> datosCronos = new Dictionary<string, string>();
        datosCronos.Add("Protagonista", "Cronos");
        datosCronos.Add("LineaTemporal", "Alfa-01");
        datosCronos.Add("Reliquia", "Cristal de Rebobinado");

        Console.WriteLine("\n=== ESTADO DE CRONOS (DICCIONARIO) ===");
        Console.WriteLine("Personaje: " + datosCronos["Protagonista"]);
        Console.WriteLine("Línea temporal: " + datosCronos["LineaTemporal"]);
        Console.WriteLine("Reliquia equipada: " + datosCronos["Reliquia"]);

        // ARCHIVO (Guardar resumen del estado del juego)
        string archivo = "reporte_in_the_time.txt";

        string informacion =
            "Personaje: " + datosCronos["Protagonista"] + "\n" +
            "Línea temporal: " + datosCronos["LineaTemporal"] + "\n" +
            "Reliquia equipada: " + datosCronos["Reliquia"] + "\n" +
            "Enemigos activos restantes: " + string.Join(", ", enemigosActivos);

        File.WriteAllText(archivo, informacion);

        Console.WriteLine("\n=== ARCHIVO ===");
        Console.WriteLine("El estado de Cronos se guardó en " + archivo);

        Console.WriteLine("\nPresiona una tecla para terminar...");
        Console.ReadKey();
    }
}
 