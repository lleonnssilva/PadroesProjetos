namespace FactoryMethod_Processar_Pedido
{
    public abstract class ProcessadorPedidoFactory
    {
        public abstract ProcessadorPedido CriarProcessador();
    }
}
