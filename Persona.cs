using System;
public class Persona
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int Edad { get; set; }
    public void Saludar()
    {
        Console.WriteLine("Hola, mi nombre es " + Nombre + "Valeria " + Apellido + " Martinez " + Edad + " 22 años");
        Console.WriteLine("Hola, mi nombre es " + Nombre + "Diego " + Apellido + " Hernandez " + Edad + " 28 años");    
    } 
}