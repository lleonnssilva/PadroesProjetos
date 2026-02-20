using FactoryMethod_Assinatura.Entities;
using FactoryMethod_Assinatura.ValueObjects;

namespace FactoryMethod_Assinatura.Factories
{
    public class MensalFactory : AssinaturaFactory
    {
        public override Assinatura Criar(decimal valor)
        {
            var inicio = DateTime.Now;
            var fim = inicio.AddDays(30);
            return new Assinatura(valor, new Periodo(inicio, fim), "Mensal");
        }
    }
}
