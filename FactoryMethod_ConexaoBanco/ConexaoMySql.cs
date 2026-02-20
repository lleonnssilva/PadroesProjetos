namespace FactoryMethod_ConexaoBanco
{
    public class ConexaoMySql : IConexao
    {
        public void Conectar()
        {
            Console.WriteLine("Conectando ao MySQL...");
        }
    }
}
