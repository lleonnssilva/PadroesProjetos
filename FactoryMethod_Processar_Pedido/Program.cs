using FactoryMethod_Processar_Pedido;

class Program
{
    static void Main(string[] args)
    {
        Pedido pedido = new Pedido { Valor = 1000m };

        ProcessadorPedidoFactory factory;

        factory = new BrasilFactory();
        ProcessadorPedido processadorBR = factory.CriarProcessador();
        processadorBR.Processar(pedido);

        factory = new EUAFactory();
        ProcessadorPedido processadorEUA = factory.CriarProcessador();
        processadorEUA.Processar(pedido);

        Console.ReadLine();
    }
}