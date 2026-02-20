namespace FactoryMethod_Logistica
{
    public class Caminhao : ITransporte
    {
        public void Entregar()
        {
            Console.WriteLine("Entrega realizada por caminhão.");
        }
    }
}
