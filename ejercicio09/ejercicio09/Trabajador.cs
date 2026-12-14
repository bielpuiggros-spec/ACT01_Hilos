namespace Ejercicio09
{
    class Trabajador
    {
        private Banco banco;
        private BufferTransacciones buffer;

        public Trabajador(Banco banco, BufferTransacciones buffer)
        {
            this.banco = banco;
            this.buffer = buffer;
        }

        public void Run()
        {
            while (true)
            {
                Transaccion t = buffer.Extraer();

                if (t == null)
                {
                    break;
                }

                banco.Transferir(t);
            }
        }
    }
}