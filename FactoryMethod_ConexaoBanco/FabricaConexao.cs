namespace FactoryMethod_ConexaoBanco
{
    public abstract class FabricaConexao
    {
        // Factory Method
        protected abstract IConexao CriarConexao();

        public void AbrirConexao()
        {
            IConexao conexao = CriarConexao();
            conexao.Conectar();
        }
    }
}
