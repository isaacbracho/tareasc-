using System;

public class Acceso
{
    public static void Main(string[] args)
    {
        VerificarContrasena();
    }

    public static void VerificarContrasena()
    {
        string contrasenaCorrecta = "secreto123";
        string contrasenaIngresada = "";

        while (contrasenaIngresada != contrasenaCorrecta)
        {
            Console.Write("Por favor, ingresa la contraseña: ");
            contrasenaIngresada = Console.ReadLine();

            if (contrasenaIngresada != contrasenaCorrecta)
            {
                Console.WriteLine("Contraseña incorrecta. Inténtalo de nuevo.");
            }
        }

        Console.WriteLine("¡Acceso concedido!");
    }
}