using System;
using System.Threading;

namespace Ejercicio06
{
    class Cuenta
    {
        private int saldo;
        private readonly object bloqueo = new object();

        public Cuenta(int inicial)
        {
            saldo = inicial;
        }

        public int Saldo
        {
            get { return saldo; }
        }

        public void IngresarSinLock(int cantidad)
        {
            saldo += cantidad;
        }

        public void RetirarSinLock(int cantidad)
        {
            saldo -= cantidad;
        }

        public void IngresarLock(int cantidad)
        {
            lock (bloqueo)
            {
                saldo += cantidad;
            }
        }

        public void RetirarLock(int cantidad)
        {
            lock (bloqueo)
            {
                saldo -= cantidad;
            }
        }

        public void Ingresar(int cantidad)
        {
            lock (bloqueo)
            {
                saldo += cantidad;
                Console.WriteLine("Ingreso: " + cantidad + " Saldo: " + saldo);
                Monitor.PulseAll(bloqueo);
            }
        }

        public void Retirar(int cantidad)
        {
            lock (bloqueo)
            {
                while (saldo < cantidad)
                {
                    Console.WriteLine("Esperando saldo suficiente");
                    Monitor.Wait(bloqueo);
                }

                saldo -= cantidad;
                Console.WriteLine("Retirada: " + cantidad + " Saldo: " + saldo);
            }
        }
    }

    class Program
    {
        static void ParteA(bool seguro)
        {
            Cuenta c = new Cuenta(10000);

            Thread ingreso = new Thread(() =>
            {
                for (int i = 0; i < 500000; i++)
                {
                    if (seguro)
                        c.IngresarLock(10);
                    else
                        c.IngresarSinLock(10);
                }
            });

            Thread retirada = new Thread(() =>
            {
                for (int i = 0; i < 500000; i++)
                {
                    if (seguro)
                        c.RetirarLock(10);
                    else
                        c.RetirarSinLock(10);
                }
            });

            ingreso.Start();
            retirada.Start();

            ingreso.Join();
            retirada.Join();

            Console.WriteLine("Saldo final: " + c.Saldo + " (esperado 10000)");
        }

        static void Main()
        {
            Console.WriteLine("PARTE A - SIN LOCK");

            for (int i = 0; i < 3; i++)
                ParteA(false);

            Console.WriteLine("\nPARTE A - CON LOCK");

            for (int i = 0; i < 3; i++)
                ParteA(true);

            Console.WriteLine("\nPARTE B - RETIRAR SIN SALDO");

            Cuenta cuenta = new Cuenta(0);

            Thread retirar = new Thread(() => cuenta.Retirar(50));

            Thread ingresar = new Thread(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(100);
                    cuenta.Ingresar(10);
                }
            });

            retirar.Start();
            ingresar.Start();

            retirar.Join();
            ingresar.Join();

            Console.WriteLine("Saldo final: " + cuenta.Saldo);
        }
    }
}