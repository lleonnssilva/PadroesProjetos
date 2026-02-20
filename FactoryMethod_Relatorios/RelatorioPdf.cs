namespace FactoryMethod_Relatorios
{
    public class RelatorioPdf : IRelatorio
    {
        public void Gerar(string dados)
        {
            Console.WriteLine("Formatando dados para PDF...");
            Console.WriteLine("Gerando arquivo PDF com dados: " + dados);
        }
    }

}
