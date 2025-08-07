using System;

public class VerificadorNumero
{
    public void Verificar(int numero)
    {
        if (numero > 0)
        {
            Console.WriteLine("El numero es positivo.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("El numero es negativo.");
        }
        else
        {
            Console.WriteLine("El numero es cero.");
        }
    }
}

public class Programa
{
    public static void Main(string[] args)
    {
        VerificadorNumero verificador = new VerificadorNumero();

        Console.WriteLine("Verificando el 10:");
        verificador.Verificar(10); 

        Console.WriteLine("\nVerificando el -5:");
        verificador.Verificar(-5); 

        Console.WriteLine("\nVerificando el 0:");
        verificador.Verificar(0); 
    }
}