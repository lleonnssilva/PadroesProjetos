namespace FactoryMethod_Processar_Pagamentos
{
    public abstract class ProcessadorPagamento
    {
        // Factory Method
        protected abstract IPagamento CriarPagamento();

        public void ExecutarPagamento(decimal valor)
        {
            IPagamento pagamento = CriarPagamento();
            pagamento.Processar(valor);
        }
    }
}
