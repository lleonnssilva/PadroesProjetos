namespace FactoryMethod_Relatorios
{
    public class RelatorioCsv : IRelatorio
    {
        public void Gerar(string dados)
        {
            Console.WriteLine("Gerando arquivo CSV simples com dados: " + dados);
        }
    }
}
