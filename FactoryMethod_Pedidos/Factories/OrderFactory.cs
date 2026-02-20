using FactoryMethod_Pedidos.Entities;

namespace FactoryMethod_Pedidos.Factories
{
    public static class OrderFactory
    {
        public static Order Create(List<OrderItem> items)
        {
            // Aqui podem existir outras regras de negócio, como limite de itens ou validações específicas
            return new Order(items);
        }
    }
}
