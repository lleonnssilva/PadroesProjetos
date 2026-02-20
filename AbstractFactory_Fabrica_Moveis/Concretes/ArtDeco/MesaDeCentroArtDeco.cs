using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis.Concretes.ArtDeco
{
    public class MesaDeCentroArtDeco : IMesaDeCentro
    {
        public string Descricao() => "Mesa de Centro ArtDeco";
    }
}
