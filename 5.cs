using System;

public class TablaMultiplicar
{
    public static void Main(string[] args)
    {
        ImprimirTablaDelSiete();
    }

    public static void ImprimirTablaDelSiete()
    {
        Console.WriteLine("--- Tabla de Multiplicar del 7 ---");
        for (int i = 1; i <= 10; i++)
        {
            int resultado = 7 * i;
            Console.WriteLine($"7 x {i} = {resultado}");
        }
        Console.WriteLine("----------------------------------");
    }
}