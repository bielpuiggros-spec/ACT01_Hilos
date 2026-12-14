using System;
using System.Threading;

namespace Ejercicio01
{
    class Saludo
    {
        private readonly string nombre;

        public Saludo(string nombre)
        {
            this.nombre = nombre;
        }

        public void Run()
        {
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine(nombre + ": " + i);
                Thread.Sleep(100);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Saludo a = new Saludo("Eric");
            Saludo b = new Saludo("Josep");

            Thread hilo1 = new Thread(a.Run);
            Thread hilo2 = new Thread(b.Run);

            hilo1.Start();
            hilo2.Start();

            hilo1.Join();
            hilo2.Join();

            Console.WriteLine("Fin de Main");
        }
    }
}