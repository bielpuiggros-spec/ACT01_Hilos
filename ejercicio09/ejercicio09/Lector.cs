using System;

namespace Ejercicio09
{
    class Lector
    {
        private BufferTransacciones buffer;

        public Lector(BufferTransacciones buffer)
        {
            this.buffer = buffer;
        }

        public void Run()
        {
            Random random = new Random();

            for (int i = 0; i < 200; i++)
            {
                int origen = random.Next(0, 5);
                int destino = random.Next(0, 5);

                while (origen == destino)
                {
                    destino = random.Next(0, 5);
                }

                int cantidad = random.Next(1, 601);

                Transaccion t = new Transaccion(origen, destino, cantidad);

                buffer.Almacenar(t);
            }

            for (int i = 0; i < 3; i++)
            {
                buffer.Almacenar(null);
            }
        }
    }
}