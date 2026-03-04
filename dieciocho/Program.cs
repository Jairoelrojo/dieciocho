// Desarrolle un programa que permita registrar usuarios y validar si ya existen antes de agregarlos.


using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, string> usuarios = new Dictionary<string, string>();
        string opcion = "";

        while (opcion != "S" && opcion != "s")
        {
            Console.Write("Ingrese nombre de usuario: ");
            string nombre = Console.ReadLine();

            if (usuarios.ContainsKey(nombre))
            {
                Console.WriteLine("Ese usuario ya existe.");
            }
            else
            {
                Console.Write("Ingrese contraseña: ");
                string contrasena = Console.ReadLine();

                usuarios.Add(nombre, contrasena);
                Console.WriteLine("Usuario registrado correctamente.");
            }

            Console.WriteLine("¿Desea salir? Presione S o s ");
            Console.WriteLine(" O Presione cualquier otra tecla para continuar): ");
            opcion = Console.ReadLine();
        }

        
        Console.WriteLine("Usuarios registrados:");// Mostrar todos los usuarios registrados
        foreach (var usuario in usuarios)
        {
            Console.WriteLine("Usuario: " + usuario.Key + ", Contraseña: " + usuario.Value);
        }
    }
}