using System;
using System.Threading;

namespace Ejercicio03
{
    class Sumador
    {
        private readonly int[] datos;
        private readonly int ini, fin;

        public long Resultado { get; private set; }

        public Sumador(int[] datos, int ini, int fin)
        {
            this.datos = datos;
            this.ini = ini;
            this.fin = fin;
        }

        public void Run()
        {
            for (int i = ini; i < fin; i++)
            {
                Resultado += datos[i];
            }
        }
    }

    class Program
    {
        static void Main()
        {
            int[] numeros = new int[1000];

            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = i + 1;
            }

            Sumador[] sumadores = new Sumador[4];
            Thread[] hilos = new Thread[4];

            for (int i = 0; i < 4; i++)
            {
                sumadores[i] = new Sumador(numeros, i * 250, (i + 1) * 250);
                hilos[i] = new Thread(sumadores[i].Run);
                hilos[i].Start();
            }

            long total = 0;

            for (int i = 0; i < 4; i++)
            {
                hilos[i].Join();
                total += sumadores[i].Resultado;

                Console.WriteLine("Hilo " + (i + 1) + ": " + sumadores[i].Resultado);
            }

            Console.WriteLine("Total: " + total);
        }
    }
}