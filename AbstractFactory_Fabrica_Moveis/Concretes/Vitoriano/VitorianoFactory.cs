using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis.Concretes.Vitoriano
{
    public class VitorianoFactory : IMobiliarioFactory
    {
        public ICadeira CriarCadeira() => new CadeiraVitoriana();
        public ISofa CriarSofa() => new SofaVitoriano();
        public IMesaDeCentro CriarMesaDeCentro() => new MesaDeCentroVitoriana();
    }
}
