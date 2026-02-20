using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis.Concretes.ArtDeco
{
    public class ArtDecoFactory : IMobiliarioFactory
    {
        public ICadeira CriarCadeira() => new CadeiraArtDeco();
        public ISofa CriarSofa() => new SofaArtDeco();
        public IMesaDeCentro CriarMesaDeCentro() => new MesaDeCentroArtDeco();
    }
}
