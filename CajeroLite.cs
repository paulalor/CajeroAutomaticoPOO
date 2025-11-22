using System;
using System.Collections.Generic;
using System.Linq;


namespace ConsoleAppCajero
{
    public class CajeroLite
    {
        private List<Usuario> usuarios;
        private Usuario usuarioActual;

        public CajeroLite(List<Usuario> usuariosRegistrados)
        {
            usuarios = usuariosRegistrados;
        }

        public void MostrarEncabezado(string titulo)
        {
            Console.WriteLine("\n╔═══════════════════════════════════════╗");
            Console.WriteLine("║  " + titulo.PadRight(37) + "║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
        }

        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine("✓ " + mensaje);
        }

        public void MostrarError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⚠ ERROR: " + error);
            Console.ResetColor();
        }

        public bool IniciarSesion(string id, string pin)
        {
            usuarioActual = usuarios
                .FirstOrDefault(u => u.Id == id && u.Pin == pin);
            return usuarioActual != null;
        }

        public void CerrarSesion()
        {
            if (usuarioActual != null)
            {
                MostrarEncabezado("Cerrando Sesión");
                MostrarMensaje("Gracias por usar nuestro cajero automático, " + usuarioActual.Nombre);
                usuarioActual = null;
            }
        }

        public void MostrarMenu()
        {
            MostrarEncabezado("Bienvenido " + usuarioActual.Nombre);

            int opcion;
            do
            {
                MostrarEncabezado("Menú Principal");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Salir");
                Console.Write("\nSeleccione opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    EjecutarOpcion(opcion);
                }
                else
                {
                    MostrarError("Entrada inválida. Ingrese un número.");
                    opcion = 0;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione Enter para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            } while (opcion != 4);
        }

        public void EjecutarOpcion(int opcion)
        {
            switch (opcion)
            {
                case 1:
                    ConsultarSaldo();
                    break;
                case 2:
                    Depositar();
                    break;
                case 3:
                    Retirar();
                    break;
                case 4:
                    CerrarSesion();
                    break;
                default:
                    MostrarError("Opción no válida");
                    break;
            }
        }

        public void ConsultarSaldo()
        {
            if (usuarioActual == null)
            {
                MostrarError("No hay sesión activa.");
                return;
            }

            MostrarEncabezado("Consulta de Saldo");
            Console.WriteLine("Usuario: " + usuarioActual.Nombre);
            Console.WriteLine("ID: " + usuarioActual.Id);
            usuarioActual.Cuenta.MostrarSaldo();
        }

        public void Depositar()
        {
            if (usuarioActual == null)
            {
                MostrarError("No hay sesión activa.");
                return;
            }

            MostrarEncabezado("Depósito");
            Console.Write("Monto a depositar: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                usuarioActual.Cuenta.Depositar(monto);
            }
            else
            {
                MostrarError("Monto inválido.");
            }
        }

        public void Retirar()
        {
            if (usuarioActual == null)
            {
                MostrarError("No hay sesión activa.");
                return;
            }

            MostrarEncabezado("Retiro");
            Console.Write("Monto a retirar: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                usuarioActual.Cuenta.Retirar(monto);
            }
            else
            {
                MostrarError("Monto inválido.");
            }
        }

        public string ObtenerNombreUsuario()
        {
            return usuarioActual?.Nombre ?? "Sin sesión";
        }

        public decimal ObtenerSaldoActual()
        {
            return usuarioActual?.Cuenta.Saldo ?? 0;
        }
    }
}