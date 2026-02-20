using FactoryMethod_Processar_Pagamentos;

class Program
{
    static void Main(string[] args)
    {
        ProcessadorPagamento processador;

        processador = new ProcessadorCartao();
        processador.ExecutarPagamento(150.00m);

        processador = new ProcessadorPayPal();
        processador.ExecutarPagamento(299.90m);

        Console.ReadLine();
    }
}