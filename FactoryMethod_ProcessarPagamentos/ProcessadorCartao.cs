namespace FactoryMethod_Processar_Pagamentos
{
    public class ProcessadorCartao : ProcessadorPagamento
    {
        protected override IPagamento CriarPagamento()
        {
            return new PagamentoCartao();
        }
    }
}
