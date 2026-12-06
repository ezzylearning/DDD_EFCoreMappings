using OrderManager.Domain.Products;

namespace OrderManager.Domain.Orders
{
    public sealed class OrderItem
    {
        public OrderItemId Id { get; private set; }
        public ProductId ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        private OrderItem()
        {
        }

        private OrderItem(
            ProductId productId,
            int quantity,
            decimal unitPrice)
        {
            Id = new OrderItemId(Guid.NewGuid());
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        internal static OrderItem Create(
            ProductId productId,
            int quantity,
            decimal unitPrice)
        {
            if (productId.Value != Guid.Empty)
                throw new ArgumentException("Product is required.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (unitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative.");

            return new OrderItem(productId, quantity, unitPrice);
        }
    }
}
