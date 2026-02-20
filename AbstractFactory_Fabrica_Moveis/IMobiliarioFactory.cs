using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis
{
    public interface IMobiliarioFactory
    {
        ICadeira CriarCadeira();
        ISofa CriarSofa();
        IMesaDeCentro CriarMesaDeCentro();
    }
}
