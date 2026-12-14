using System;
using System.Threading;

namespace Ejercicio07
{
    class Cola
    {
        private readonly int[] datos;
        private int sigEnt, sigSal, ocupados;
        private readonly object cerrojo = new object();

        public Cola(int tam)
        {
            datos = new int[tam];
        }

        public void Almacenar(int x)
        {
            lock (cerrojo)
            {
                while (ocupados == datos.Length)
                {
                    Monitor.Wait(cerrojo);
                }

                datos[sigEnt] = x;
                sigEnt = (sigEnt + 1) % datos.Length;
                ocupados++;

                Monitor.PulseAll(cerrojo);
            }
        }

        public int Extraer()
        {
            lock (cerrojo)
            {
                while (ocupados == 0)
                {
                    Monitor.Wait(cerrojo);
                }

                int x = datos[sigSal];
                sigSal = (sigSal + 1) % datos.Length;
                ocupados--;

                Monitor.PulseAll(cerrojo);

                return x;
            }
        }
    }

    class Program
    {
        static void Ejecutar(int tam)
        {
            Cola buffer = new Cola(tam);
            long[] suma = new long[2];

            Thread prod = new Thread(() =>
            {
                for (int v = 0; v < 20; v++)
                {
                    buffer.Almacenar(v);
                }
            });

            Thread[] cons = new Thread[2];

            for (int k = 0; k < 2; k++)
            {
                int id = k;

                cons[k] = new Thread(() =>
                {
                    for (int n = 0; n < 10; n++)
                    {
                        suma[id] += buffer.Extraer();
                    }
                });
            }

            prod.Start();

            foreach (Thread c in cons)
            {
                c.Start();
            }

            prod.Join();

            foreach (Thread c in cons)
            {
                c.Join();
            }

            Console.WriteLine("Consumidor 0: " + suma[0]);
            Console.WriteLine("Consumidor 1: " + suma[1]);
            Console.WriteLine("Total: " + (suma[0] + suma[1]));
        }

        static void Main()
        {
            Console.WriteLine("COLA DE 3 HUECOS");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("\nEjecucion " + i);
                Ejecutar(3);
            }

            Console.WriteLine("\nCOLA DE 1 HUECO");
            Ejecutar(1);
        }
    }
}