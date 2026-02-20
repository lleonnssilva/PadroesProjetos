namespace FactoryMethod_Processar_Pedido
{
    public class ProcessadorPedidoEUA : ProcessadorPedido
    {
        protected override void CalcularImpostos(Pedido pedido)
        {
            Console.WriteLine("Calculando Sales Tax...");
        }

        protected override void CalcularFrete(Pedido pedido)
        {
            Console.WriteLine("Calculando frete via FedEx...");
        }

        protected override void ProcessarPagamento(Pedido pedido)
        {
            Console.WriteLine("Processando pagamento via Stripe...");
        }

        protected override void GerarDocumentoFiscal(Pedido pedido)
        {
            Console.WriteLine("Gerando Invoice...");
        }
    }
}
