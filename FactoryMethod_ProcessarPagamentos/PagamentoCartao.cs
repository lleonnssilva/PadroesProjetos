namespace FactoryMethod_Processar_Pagamentos
{
    public class PagamentoCartao : IPagamento
    {
        public void Processar(decimal valor)
        {
            Console.WriteLine("Processando pagamento no CARTÃO no valor de R$ " + valor);
        }
    }
}
