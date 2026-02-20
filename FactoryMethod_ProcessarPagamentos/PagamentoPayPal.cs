namespace FactoryMethod_Processar_Pagamentos
{
    public class PagamentoPayPal : IPagamento
    {
        public void Processar(decimal valor)
        {
            Console.WriteLine("Processando pagamento via PAYPAL no valor de R$ " + valor);
        }
    }
}
