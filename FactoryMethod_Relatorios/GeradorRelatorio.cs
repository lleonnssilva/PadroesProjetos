namespace FactoryMethod_Relatorios
{
    public abstract class GeradorRelatorio
    {
        // Factory Method
        protected abstract IRelatorio CriarRelatorio();

        // Template Method
        public void GerarRelatorio()
        {
            string dados = BuscarDados();
            IRelatorio relatorio = CriarRelatorio();
            relatorio.Gerar(dados);
            Salvar();
        }

        private string BuscarDados()
        {
            Console.WriteLine("Buscando dados do banco...");
            return "Vendas do mês";
        }

        private void Salvar()
        {
            Console.WriteLine("Salvando arquivo no disco...");
        }
    }
}
