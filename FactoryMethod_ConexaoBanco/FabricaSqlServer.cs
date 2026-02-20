namespace FactoryMethod_ConexaoBanco
{
    public class FabricaSqlServer : FabricaConexao
    {
        protected override IConexao CriarConexao()
        {
            return new ConexaoSqlServer();
        }
    }
}
