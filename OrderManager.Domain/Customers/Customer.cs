using OrderManager.Domain.Shared;

namespace OrderManager.Domain.Customers
{
    public sealed class Customer
    {
        public CustomerId Id { get; private set; }
        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }
        public string Email { get; private set; }
        public Address BillingAddress { get; private set; }

        private Customer()
        {
        }

        private Customer(
            string? firstName,
            string? lastName,
            string email,
            Address billingAddress)
        {
            Id = new CustomerId(Guid.NewGuid());
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            BillingAddress = billingAddress;
        }

        public static Customer Create(
            string? firstName,
            string? lastName,
            string email,
            Address billingAddress)
        {
            ArgumentNullException.ThrowIfNull(email);

            return new Customer(
                firstName,
                lastName,
                email,
                billingAddress);
        }
    }
}
