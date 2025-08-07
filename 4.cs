using System;

public class CategorizadorEdad
{
    public static void Main(string[] args)
    {
        
        ClasificarEdad(8);
        ClasificarEdad(15);
        ClasificarEdad(35);
        ClasificarEdad(70);
        ClasificarEdad(-5); 
    }

    public static void ClasificarEdad(int edad)
    {
        if (edad >= 0 && edad <= 12)
        {
            Console.WriteLine($"La edad {edad} corresponde a un: Niño");
        }
        else if (edad >= 13 && edad <= 17)
        {
            Console.WriteLine($"La edad {edad} corresponde a un: Adolescente");
        }
        else if (edad >= 18 && edad <= 59)
        {
            Console.WriteLine($"La edad {edad} corresponde a un: Adulto");
        }
        else if (edad >= 60)
        {
            Console.WriteLine($"La edad {edad} corresponde a un: Adulto Mayor");
        }
        else
        {
            Console.WriteLine("La edad ingresada no es valida.");
        }
    }
}