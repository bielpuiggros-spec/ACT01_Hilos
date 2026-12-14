namespace Ejercicio09
{
    class CuentaBancaria
    {
        public int Saldo { get; private set; }

        public CuentaBancaria(int inicial)
        {
            Saldo = inicial;
        }

        public void Ingreso(int cantidad)
        {
            Saldo += cantidad;
        }

        public bool Reintegro(int cantidad)
        {
            if (Saldo < cantidad)
            {
                return false;
            }

            Saldo -= cantidad;
            return true;
        }
    }
}