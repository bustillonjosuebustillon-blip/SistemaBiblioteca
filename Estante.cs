using System;
using System.Collections.Generic;

public class Estante
{
    public int NumeroEstante { get; set; }
    public int Capacidadmaxima { get; set; }
    public List<Libro> LibrosEnEstante { get; set; } = new List<Libro>();
    public void MostrarContenido()
    {
        Console.WriteLine("Estante: " + NumeroEstante);
        Console.WriteLine("Capacidad: " + Capacidadmaxima);
        Console.WriteLine("Libros:");
        foreach (var libro in LibrosEnEstante)
        {
            libro.MostrarInformacion();
        }
    }
    
}