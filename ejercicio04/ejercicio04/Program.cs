using System;
using System.Threading;

namespace Ejercicio04
{
    class Program
    {
        static void Main()
        {
            Thread t = new Thread(() => Thread.Sleep(500));

            Console.WriteLine("Antes de Start: " + t.ThreadState);

            t.Start();

            Console.WriteLine("Despues de Start: " + t.ThreadState);

            Thread.Sleep(100);

            Console.WriteLine("Despues de Sleep: " + t.ThreadState);

            t.Join();

            Console.WriteLine("Despues de Join: " + t.ThreadState);
            Console.WriteLine("IsAlive: " + t.IsAlive);
        }
    }
}