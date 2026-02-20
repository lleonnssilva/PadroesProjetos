namespace FactoryMethod_ConexaoBanco
{
    public class ConexaoSqlServer : IConexao
    {
        public void Conectar()
        {
            Console.WriteLine("Conectando ao SQL Server...");
        }
    }
}
