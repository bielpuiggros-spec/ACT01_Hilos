using System;
using System.Threading;

namespace Ejercicio09
{
    class Program
    {
        static void Ejecutar()
        {
            Banco banco = new Banco();
            BufferTransacciones buffer = new BufferTransacciones();

            Lector lector = new Lector(buffer);
            Thread hiloLector = new Thread(lector.Run);

            Thread[] trabajadores = new Thread[3];

            for (int i = 0; i < 3; i++)
            {
                Trabajador trabajador = new Trabajador(banco, buffer);
                trabajadores[i] = new Thread(trabajador.Run);
                trabajadores[i].Start();
            }

            hiloLector.Start();
            hiloLector.Join();

            foreach (Thread hilo in trabajadores)
            {
                hilo.Join();
            }

            banco.MostrarResultados();
        }

        static void Main()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("\nEJECUCION " + i);
                Ejecutar();
            }

            Console.WriteLine("\nPrograma finalizado");
        }
    }
}