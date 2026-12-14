using System.Threading;

namespace Ejercicio09
{
    class BufferTransacciones
    {
        private Transaccion[] datos = new Transaccion[10];
        private int entrada, salida, ocupados;

        private readonly object cerrojo = new object();

        public void Almacenar(Transaccion t)
        {
            lock (cerrojo)
            {
                while (ocupados == datos.Length)
                {
                    Monitor.Wait(cerrojo);
                }

                datos[entrada] = t;
                entrada = (entrada + 1) % datos.Length;
                ocupados++;

                Monitor.PulseAll(cerrojo);
            }
        }

        public Transaccion Extraer()
        {
            lock (cerrojo)
            {
                while (ocupados == 0)
                {
                    Monitor.Wait(cerrojo);
                }

                Transaccion t = datos[salida];
                salida = (salida + 1) % datos.Length;
                ocupados--;

                Monitor.PulseAll(cerrojo);

                return t;
            }
        }
    }
}