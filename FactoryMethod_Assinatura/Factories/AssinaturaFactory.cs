using FactoryMethod_Assinatura.Entities;

namespace FactoryMethod_Assinatura.Factories
{

        public abstract class AssinaturaFactory
        {
            // Factory Method
            public abstract Assinatura Criar(decimal valor);
        }
    
}
