using System;
using System.Threading;

namespace Ejercicio08
{
    class Hilo
    {
        private string nombre;

        public Hilo(string nombre)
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

    class Sumador
    {
        private int[] datos;
        public long Resultado;

        public Sumador(int[] datos)
        {
            this.datos = datos;
        }

        public void Run()
        {
            for (int i = 0; i < datos.Length; i++)
            {
                Resultado += datos[i];
            }
        }
    }

    class CuentaC
    {
        private int saldo;
        private readonly object cerrojo = new object();

        public void Ingresar(int cantidad)
        {
            lock (cerrojo)
            {
                saldo += cantidad;
                Monitor.PulseAll(cerrojo);
            }
        }

        public void Retirar(int cantidad)
        {
            lock (cerrojo)
            {
                while (saldo < cantidad)
                {
                    Monitor.Wait(cerrojo);
                }

                saldo -= cantidad;
                Console.WriteLine("Saldo restante: " + saldo);
            }
        }
    }

    class AvisoD
    {
        private readonly object cerrojo = new object();
        private bool listo;

        public void Avisar()
        {
            lock (cerrojo)
            {
                listo = true;
                Monitor.PulseAll(cerrojo);
            }
        }

        public void Esperar()
        {
            lock (cerrojo)
            {
                while (!listo)
                {
                    Monitor.Wait(cerrojo);
                }

                Console.WriteLine("Aviso recibido correctamente");
            }
        }
    }

    class ContadorE
    {
        public int Valor;
        private readonly object cerrojo = new object();

        public void Incrementar()
        {
            lock (cerrojo)
            {
                Valor++;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("ERROR A CORREGIDO");

            Hilo uno = new Hilo("Jamaica");
            Hilo dos = new Hilo("Fiji");

            Thread hilo1 = new Thread(uno.Run);
            Thread hilo2 = new Thread(dos.Run);

            hilo1.Start();
            hilo2.Start();

            hilo1.Join();
            hilo2.Join();

            Console.WriteLine("Los dos hilos han terminado");

            Console.WriteLine("\nERROR B CORREGIDO");

            int[] datos = new int[5000000];

            for (int i = 0; i < datos.Length; i++)
            {
                datos[i] = 1;
            }

            Sumador s = new Sumador(datos);

            Thread t = new Thread(s.Run);
            t.Start();
            t.Join();

            Console.WriteLine("Suma: " + s.Resultado);

            Console.WriteLine("\nERROR C CORREGIDO");

            CuentaC cuenta = new CuentaC();

            Thread cliente1 = new Thread(() => cuenta.Retirar(50));
            Thread cliente2 = new Thread(() => cuenta.Retirar(50));

            cliente1.Start();
            cliente2.Start();

            cuenta.Ingresar(50);
            Thread.Sleep(100);
            cuenta.Ingresar(50);

            cliente1.Join();
            cliente2.Join();

            Console.WriteLine("\nERROR D CORREGIDO");

            AvisoD aviso = new AvisoD();

            Thread espera = new Thread(aviso.Esperar);

            espera.Start();
            aviso.Avisar();
            espera.Join();

            Console.WriteLine("\nERROR E CORREGIDO");

            ContadorE contador = new ContadorE();
            Thread[] hilos = new Thread[4];

            for (int i = 0; i < 4; i++)
            {
                hilos[i] = new Thread(() =>
                {
                    for (int j = 0; j < 100000; j++)
                    {
                        contador.Incrementar();
                    }
                });

                hilos[i].Start();
            }

            foreach (Thread h in hilos)
            {
                h.Join();
            }

            Console.WriteLine("Esperado: 400000");
            Console.WriteLine("Obtenido: " + contador.Valor);

            Console.WriteLine("\nTodos los errores corregidos");
        }
    }
}