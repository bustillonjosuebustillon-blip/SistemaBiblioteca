using System;
public class Libro
{
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AñoPublicacion { get; set; }
    public void MostrarInformacion()
    {
        Console.WriteLine("Titulo: " + Titulo);
        Console.WriteLine("Autor: " + Autor);
        Console.WriteLine("Año: " + AñoPublicacion);
        Console.WriteLine("-----------------------");
    }
}