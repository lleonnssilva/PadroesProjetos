namespace FactoryMethod_Logistica
{
    public class Navio : ITransporte
    {
        public void Entregar()
        {
            Console.WriteLine("Entrega realizada por Navio.");
        }
    }
}
