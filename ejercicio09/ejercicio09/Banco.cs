using System;

namespace Ejercicio09
{
    class Banco
    {
        private CuentaBancaria[] cuentas = new CuentaBancaria[5];
        private readonly object cerrojo = new object();

        private int aplicadas;
        private int rechazadas;

        public Banco()
        {
            for (int i = 0; i < 5; i++)
            {
                cuentas[i] = new CuentaBancaria(1000);
            }
        }

        public void Transferir(Transaccion t)
        {
            lock (cerrojo)
            {
                if (cuentas[t.Origen].Reintegro(t.Cantidad))
                {
                    cuentas[t.Destino].Ingreso(t.Cantidad);
                    aplicadas++;
                }
                else
                {
                    rechazadas++;
                }
            }
        }

        public void MostrarResultados()
        {
            int total = 0;

            for (int i = 0; i < cuentas.Length; i++)
            {
                Console.WriteLine("Cuenta " + (i + 1) + ": " + cuentas[i].Saldo);
                total += cuentas[i].Saldo;
            }

            Console.WriteLine("Saldo total: " + total);
            Console.WriteLine("Aplicadas: " + aplicadas);
            Console.WriteLine("Rechazadas: " + rechazadas);
            Console.WriteLine("Total transferencias: " + (aplicadas + rechazadas));
        }
    }
}