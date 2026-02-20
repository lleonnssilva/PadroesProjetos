using FactoryMethod_Assinatura.Entities;
using FactoryMethod_Assinatura.ValueObjects;

namespace FactoryMethod_Assinatura.Factories
{
    public class AnualFactory : AssinaturaFactory
    {
        public override Assinatura Criar(decimal valor)
        {
            var inicio = DateTime.Now;
            var fim = inicio.AddYears(1);
            var valorComDesconto = valor * 0.9m; // 10% de desconto
            return new Assinatura(valorComDesconto, new Periodo(inicio, fim), "Anual");
        }
    }
}
