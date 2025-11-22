using System;
using System.Collections.Generic;

namespace ConsoleAppCajero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear usuarios con sus cuentas
            List<Usuario> usuarios = new List<Usuario>
            {
                new Usuario("samuel12x", "12332", "Samuel", new Cuenta(1000)),
                new Usuario("user2", "90009", "Pedro", new Cuenta(2500)),
                new Usuario("userx", "111111", "Jair", new Cuenta(500)),
                new Usuario("user3", "555222", "Erika", new Cuenta(3000))
            };

            // Crear instancia del cajero
            CajeroLite cajero = new CajeroLite(usuarios);

            // Pantalla de bienvenida
            cajero.MostrarEncabezado("BIENVENIDO AL CAJERO AUTOMÁTICO");

            // Intentar iniciar sesión
            bool sesionIniciada = false;
            int intentos = 0;
            int maxIntentos = 3;

            while (!sesionIniciada && intentos < maxIntentos)
            {
                Console.WriteLine("\n--- Inicio de Sesión ---");
                Console.Write("Ingrese su ID de usuario: ");
                string id = Console.ReadLine();

                Console.Write("Ingrese su PIN: ");
                string pin = Console.ReadLine();

                sesionIniciada = cajero.IniciarSesion(id, pin);

                if (!sesionIniciada)
                {
                    intentos++;
                    cajero.MostrarError($"Credenciales incorrectas. Intentos restantes: {maxIntentos - intentos}");

                    if (intentos >= maxIntentos)
                    {
                        cajero.MostrarEncabezado("ACCESO DENEGADO");
                        cajero.MostrarError("Demasiados intentos fallidos. El sistema se cerrará.");
                        Console.WriteLine("\nPresione Enter para salir...");
                        Console.ReadLine();
                        return;
                    }
                }
            }

            if (sesionIniciada)
            {
                Console.Clear();
                cajero.MostrarMenu();
            }

            cajero.MostrarEncabezado("HASTA PRONTO");
            cajero.MostrarMensaje("Gracias por usar nuestro cajero automático");
            Console.WriteLine("\nPresione Enter para salir...");
            Console.ReadLine();
        }
    }
}

