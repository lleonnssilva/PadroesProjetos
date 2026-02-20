using FactoryMethod_Pedidos.ValueObjects;

namespace FactoryMethod_Pedidos.Entities
{
    public class OrderItem
    {
        public Guid ProductId { get; }
        public int Quantity { get; }
        public Money Price { get; }

        public OrderItem(Guid productId, int quantity, Money price)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");
            ProductId = productId;
            Quantity = quantity;
            Price = price ?? throw new ArgumentNullException(nameof(price));
        }

        public Money TotalPrice()
        {
            return new Money(Price.Amount * Quantity, Price.Currency);
        }
    }
}
