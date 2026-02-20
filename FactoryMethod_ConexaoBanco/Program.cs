using FactoryMethod_ConexaoBanco;

class Program
{
    static void Main(string[] args)
    {
        FabricaConexao fabrica;

        fabrica = new FabricaSqlServer();
        fabrica.AbrirConexao();

        fabrica = new FabricaMySql();
        fabrica.AbrirConexao();

        Console.ReadLine();
    }
}