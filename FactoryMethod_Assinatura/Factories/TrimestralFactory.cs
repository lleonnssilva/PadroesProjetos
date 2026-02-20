using FactoryMethod_Assinatura.Entities;
using FactoryMethod_Assinatura.ValueObjects;

namespace FactoryMethod_Assinatura.Factories
{
    public class TrimestralFactory : AssinaturaFactory
    {
        public override Assinatura Criar(decimal valor)
        {
            var inicio = DateTime.Now;
            var fim = inicio.AddDays(90);
            return new Assinatura(valor, new Periodo(inicio, fim), "Trimestral");
        }
    }
}
