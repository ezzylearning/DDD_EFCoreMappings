using OrderManager.Domain.Customers;
using OrderManager.Domain.Products;
using OrderManager.Domain.Shared;

namespace OrderManager.Domain.Orders
{
    public sealed class Order
    {
        private readonly List<OrderItem> _items = [];

        public OrderId Id { get; private set; }
        public CustomerId CustomerId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public Address ShippingAddress { get; private set; }

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        private Order()
        {
        }
        
        private Order(
            CustomerId customerId,
            Address shippingAddress)
        {
            Id = new OrderId(Guid.NewGuid());
            CustomerId = customerId;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.Draft;
            ShippingAddress = shippingAddress;
        }

        public static Order Create(
            CustomerId customerId,
            Address shippingAddress)
        {
            ArgumentNullException.ThrowIfNull(shippingAddress);

            return new Order(
                customerId,
                shippingAddress);
        }

        public void AddItem(
            ProductId productId,
            int quantity,
            decimal unitPrice)
        {
            if (Status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Items can only be added to draft orders.");

            var item = OrderItem.Create(
                productId,
                quantity,
                unitPrice);

            _items.Add(item);
        }

        public void Submit()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException(
                    "An order must contain at least one item.");

            if (Status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Only draft orders can be submitted.");

            Status = OrderStatus.Submitted;
        }
    }
}
