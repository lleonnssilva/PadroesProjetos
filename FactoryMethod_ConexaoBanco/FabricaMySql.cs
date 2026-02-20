namespace FactoryMethod_ConexaoBanco
{
    public class FabricaMySql : FabricaConexao
    {
        protected override IConexao CriarConexao()
        {
            return new ConexaoMySql();
        }
    }
}
