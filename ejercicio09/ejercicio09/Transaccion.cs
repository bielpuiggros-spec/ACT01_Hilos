namespace Ejercicio09
{
    class Transaccion
    {
        public int Origen;
        public int Destino;
        public int Cantidad;

        public Transaccion(int origen, int destino, int cantidad)
        {
            Origen = origen;
            Destino = destino;
            Cantidad = cantidad;
        }
    }
}