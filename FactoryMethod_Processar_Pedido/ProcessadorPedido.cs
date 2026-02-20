namespace FactoryMethod_Processar_Pedido
{
    public abstract class ProcessadorPedido
    {
        public void Processar(Pedido pedido)
        {
            Validar(pedido);
            CalcularImpostos(pedido);
            CalcularFrete(pedido);
            ProcessarPagamento(pedido);
            GerarDocumentoFiscal(pedido);
            Console.WriteLine("Pedido finalizado.\n");
        }

        protected abstract void CalcularImpostos(Pedido pedido);
        protected abstract void CalcularFrete(Pedido pedido);
        protected abstract void ProcessarPagamento(Pedido pedido);
        protected abstract void GerarDocumentoFiscal(Pedido pedido);

        private void Validar(Pedido pedido)
        {
            Console.WriteLine("Validando pedido...");
        }
    }
}
