using FactoryMethod_Pedidos.Entities;
using FactoryMethod_Pedidos.Factories;
using FactoryMethod_Pedidos.ValueObjects;

namespace FactoryMethod_Pedidos.Services
{
    public class OrderService
    {
        public void PlaceOrder()
        {
            var items = new List<OrderItem>
        {
            new OrderItem(Guid.NewGuid(), 2, new Money(50, "R$")),
            new OrderItem(Guid.NewGuid(), 1, new Money(100, "R$")),
            new OrderItem(Guid.NewGuid(), 10, new Money(500, "R$")),
            new OrderItem(Guid.NewGuid(), 6, new Money(300, "R$"))
        };

            var order = OrderFactory.Create(items);

            Console.WriteLine($"Order {order.Id} criado com total {order.Total.Amount} {order.Total.Currency}");
        }
    }
}
