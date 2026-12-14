using System;
using System.Threading;

namespace Ejercicio05
{
    class Contador
    {
        public int Valor;
        private readonly object bloqueo = new object();

        public void Incrementar()
        {
            Valor++;
        }

        public void IncrementarLock()
        {
            lock (bloqueo)
            {
                Valor++;
            }
        }

        public void IncrementarInterlocked()
        {
            Interlocked.Increment(ref Valor);
        }
    }

    class Program
    {
        static void Ejecutar(int opcion)
        {
            Contador c = new Contador();
            Thread[] hilos = new Thread[4];

            for (int i = 0; i < 4; i++)
            {
                hilos[i] = new Thread(() =>
                {
                    for (int j = 0; j < 100000; j++)
                    {
                        if (opcion == 1)
                            c.Incrementar();
                        else if (opcion == 2)
                            c.IncrementarLock();
                        else
                            c.IncrementarInterlocked();
                    }
                });

                hilos[i].Start();
            }

            foreach (Thread hilo in hilos)
            {
                hilo.Join();
            }

            Console.WriteLine("Esperado: 400000 Obtenido: " + c.Valor);
        }

        static void Main()
        {
            Console.WriteLine("SIN PROTECCION");

            for (int i = 0; i < 5; i++)
                Ejecutar(1);

            Console.WriteLine("\nCON LOCK");

            for (int i = 0; i < 5; i++)
                Ejecutar(2);

            Console.WriteLine("\nCON INTERLOCKED");

            for (int i = 0; i < 5; i++)
                Ejecutar(3);
        }
    }
}