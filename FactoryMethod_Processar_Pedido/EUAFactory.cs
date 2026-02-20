namespace FactoryMethod_Processar_Pedido
{
    public class EUAFactory : ProcessadorPedidoFactory
    {
        public override ProcessadorPedido CriarProcessador()
        {
            return new ProcessadorPedidoEUA();
        }
    }
}
