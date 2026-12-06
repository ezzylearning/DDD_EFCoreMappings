namespace OrderManager.Domain.Products
{
    public sealed class Product
    {
        public ProductId Id { get; private set; }
        public string Name { get; private set; }
        public string? QuantityPerUnit { get; private set; }
        public decimal? UnitPrice { get; private set; }
        public int? UnitsInStock { get; private set; }

        private Product()
        {
        }

        private Product(
            string name,
            string? quantityPerUnit,
            decimal? unitPrice,
            int? unitsInStock)
        {
            Id = new ProductId(Guid.NewGuid());
            Name = name;
            QuantityPerUnit = quantityPerUnit;
            UnitPrice = unitPrice;
            UnitsInStock = unitsInStock;
        }

        public static Product Create(
            string name,
            string? quantityPerUnit,
            decimal? unitPrice,
            int? unitsInStock)
        {
            ArgumentNullException.ThrowIfNull(name);

            return new Product(
                name,
                quantityPerUnit,
                unitPrice,
                unitsInStock);
        }
    }
}
