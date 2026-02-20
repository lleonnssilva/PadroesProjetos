namespace FactoryMethod_Processar_Pagamentos
{
    public class ProcessadorPayPal : ProcessadorPagamento
    {
        protected override IPagamento CriarPagamento()
        {
            return new PagamentoPayPal();
        }
    }
}
