using System;

namespace ConsoleAppCajero
{
    public class Cuenta
    {
        private decimal saldo;

        public decimal Saldo
        {
            get { return saldo; }
            set
            {
                if (value >= 0)
                    saldo = value;
                else
                    Console.WriteLine("El saldo no puede ser negativo.");
            }
        }

        public Cuenta(decimal saldoInicial)
        {
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto >= 100)
            {
                Saldo += monto;
                Console.WriteLine("Depósito exitoso. Nuevo saldo: " + Saldo.ToString("C"));
            }
            else
            {
                Console.WriteLine("Monto inválido para depositar. El depósito debe ser mayor a $100.");
            }
        }

        public void Retirar(decimal monto)
        {
            if (monto <= 100)
            {
                Console.WriteLine("Monto inválido para retirar. El retiro debe ser mayor a $100.");
                return;
            }

            if (monto > Saldo)
            {
                Console.WriteLine("Fondos insuficientes.");
                return;
            }

            Saldo -= monto;
            Console.WriteLine("Retiro exitoso. Nuevo saldo: " + Saldo.ToString("C"));
        }

        public void MostrarSaldo()
        {
            Console.WriteLine("Saldo actual: " + Saldo.ToString("C"));
        }
    }
}