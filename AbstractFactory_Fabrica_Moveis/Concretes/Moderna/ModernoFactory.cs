using AbstractFactory_Fabrica_Moveis.Interfaces;

namespace AbstractFactory_Fabrica_Moveis.Concretes.Moderna
{
    public class ModernoFactory : IMobiliarioFactory
    {
        public ICadeira CriarCadeira() => new CadeiraModerna();
        public ISofa CriarSofa() => new SofaModerno();
        public IMesaDeCentro CriarMesaDeCentro() => new MesaDeCentroModerna();
    }
}
