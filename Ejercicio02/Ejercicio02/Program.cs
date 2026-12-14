using System;
using System.Threading;

namespace Ejercicio02
{
    class Program
    {
        static void MostrarNumeros(int inicio)
        {
            for (int i = inicio; i <= 10; i += 2)
            {
                Console.WriteLine(Thread.CurrentThread.Name + ": " + i);
                Thread.Sleep(100);
            }
        }

        static void Main()
        {
            Thread pares = new Thread(() => MostrarNumeros(0));
            Thread impares = new Thread(() => MostrarNumeros(1));

            pares.Name = "pares";
            impares.Name = "impares";

            pares.Start();
            impares.Start();

            pares.Join();
            impares.Join();

            Console.WriteLine("Fin");
        }
    }
}