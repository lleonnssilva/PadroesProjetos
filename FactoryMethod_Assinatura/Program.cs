using FactoryMethod_Assinatura.Factories;

class Program
{
    static void Main(string[] args)
    {
        AssinaturaFactory factory;

        factory = new MensalFactory();
        var mensal = factory.Criar(100m);

        factory = new TrimestralFactory();
        var trimestral = factory.Criar(250m);

        factory = new AnualFactory();
        var anual = factory.Criar(1000m);

        Console.WriteLine($"Mensal: {mensal.Valor} ({mensal.Periodo.DataInicio.ToShortDateString()} - {mensal.Periodo.DataFim.ToShortDateString()})");
        Console.WriteLine($"Trimestral: {trimestral.Valor} ({trimestral.Periodo.DataInicio.ToShortDateString()} - {trimestral.Periodo.DataFim.ToShortDateString()})");
        Console.WriteLine($"Anual: {anual.Valor} ({anual.Periodo.DataInicio.ToShortDateString()} - {anual.Periodo.DataFim.ToShortDateString()})");

        // Testando comportamento
        anual.Renovar(1000m);
        mensal.Cancelar();

        Console.ReadLine();
    }
}