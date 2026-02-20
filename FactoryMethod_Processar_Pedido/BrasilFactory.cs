namespace FactoryMethod_Processar_Pedido
{
    public class BrasilFactory : ProcessadorPedidoFactory
    {
        public override ProcessadorPedido CriarProcessador()
        {
            return new ProcessadorPedidoBrasil();
        }
    }
}
