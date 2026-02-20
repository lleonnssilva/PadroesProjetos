namespace FactoryMethod_Pagamento
{
    public class ConcreteCreator : Creator
    {
        public override PagamentoProduct FactoryMethod()
        {
            return new PagamentoContaInternacional();
            //return new PagamentoAluguel();
        }
    }
}
