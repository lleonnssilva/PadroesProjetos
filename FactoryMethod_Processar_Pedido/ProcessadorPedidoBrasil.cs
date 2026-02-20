namespace FactoryMethod_Processar_Pedido
{
    public class ProcessadorPedidoBrasil : ProcessadorPedido
    {
        protected override void CalcularImpostos(Pedido pedido)
        {
            Console.WriteLine("Calculando ICMS + IPI...");
        }

        protected override void CalcularFrete(Pedido pedido)
        {
            Console.WriteLine("Calculando frete via Correios...");
        }

        protected override void ProcessarPagamento(Pedido pedido)
        {
            Console.WriteLine("Processando pagamento via PIX...");
        }

        protected override void GerarDocumentoFiscal(Pedido pedido)
        {
            Console.WriteLine("Gerando NF-e...");
        }
    }
}
