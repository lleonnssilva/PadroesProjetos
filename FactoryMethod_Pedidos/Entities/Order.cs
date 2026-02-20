using FactoryMethod_Pedidos.ValueObjects;

namespace FactoryMethod_Pedidos.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        private readonly List<OrderItem> _items;
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public Money Total { get; private set; }

        internal Order(List<OrderItem> items)
        {
            Id = Guid.NewGuid();
            _items = items ?? throw new ArgumentNullException(nameof(items));

            if (!_items.Any())
                throw new InvalidOperationException("Order must have at least one item");

            Total = CalculateTotal();
        }

        private Money CalculateTotal()
        {
            Money total = new Money(0, _items.First().Price.Currency);
            foreach (var item in _items)
                total = total.Add(item.TotalPrice());

            return total;
        }
    }
}
