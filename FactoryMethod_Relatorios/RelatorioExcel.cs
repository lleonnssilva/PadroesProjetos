namespace FactoryMethod_Relatorios
{
    public class RelatorioExcel : IRelatorio
    {
        public void Gerar(string dados)
        {
            Console.WriteLine("Formatando dados para Excel...");
            Console.WriteLine("Gerando planilha Excel com dados: " + dados);
        }
    }
}
