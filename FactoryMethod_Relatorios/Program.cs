using FactoryMethod_Relatorios;

class Program
{
    static void Main(string[] args)
    {
        GeradorRelatorio gerador;

        gerador = new GeradorRelatorioPdf();
        gerador.GerarRelatorio();

        Console.WriteLine("----------------");

        gerador = new GeradorRelatorioExcel();
        gerador.GerarRelatorio();

        Console.ReadLine();
    }
}