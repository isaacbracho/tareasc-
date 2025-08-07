using System;

public class Programa
{
    public static void Main(string[] args)
    {
       
        VerificarParImpar(5);
        VerificarParImpar(10);
        VerificarParImpar(5); 
    }

    
    public static void VerificarParImpar(int numero)
    {
        
        if (numero % 2 == 0)
        {
            Console.WriteLine($"El numero {numero} es par.");
        }
        else
        {
            Console.WriteLine($"El numero {numero} es impar.");
        }
    }
}