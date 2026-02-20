using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis
{
    public class Loja
    {
        private readonly ICadeira _cadeira;
        private readonly ISofa _sofa;
        private readonly IMesaDeCentro _mesa;

        public Loja(IMobiliarioFactory factory)
        {
            _cadeira = factory.CriarCadeira();
            _sofa = factory.CriarSofa();
            _mesa = factory.CriarMesaDeCentro();
        }

        public void MostrarProdutos()
        {
            Console.WriteLine(_cadeira.Descricao());
            Console.WriteLine(_sofa.Descricao());
            Console.WriteLine(_mesa.Descricao());
        }
    }
}
