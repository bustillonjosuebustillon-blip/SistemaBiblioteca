using System;
public class Persona
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int Edad { get; set; }
    public void Saludar()
    {
        Console.WriteLine("Hola, mi nombre es " + Nombre + " " + Apellido + "  " + Edad + " años");
        Console.WriteLine("Hola, mi nombre es " + Nombre + " " + Apellido + "  " + Edad + " años");    
    } 
}