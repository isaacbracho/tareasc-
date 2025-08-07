using System;

public class Programa
{
    public static void Main(string[] args)
    {
        RealizarOperacion(10.5, 5.2, '+');
        RealizarOperacion(20, 4, '/');
        RealizarOperacion(7, 3, '*');
        RealizarOperacion(15, 0, '/');
        RealizarOperacion(8, 2, 'x');
    }

    public static void RealizarOperacion(double num1, double num2, char operacion)
    {
        double resultado = 0;

        switch (operacion)
        {
            case '+':
                resultado = num1 + num2;
                Console.WriteLine($"El resultado de la suma es: {resultado}");
                break;
            case '-':
                resultado = num1 - num2;
                Console.WriteLine($"El resultado de la resta es: {resultado}");
                break;
            case '*':
                resultado = num1 * num2;
                Console.WriteLine($"El resultado de la multiplicación es: {resultado}");
                break;
            case '/':
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                    Console.WriteLine($"El resultado de la división es: {resultado}");
                }
                else
                {
                    Console.WriteLine("Error: No se puede dividir por cero.");
                }
                break;
            default:
                Console.WriteLine("Error: Operación no válida. Use '+', '-', '*' o '/'.");
                break;
        }
    }
}