namespace OrderManager.Domain.Shared
{
    public sealed record Address
    {
        public string Street { get; init; }
        public string City { get; init; }
        public string PostalCode { get; init; }
        public string Country { get; init; }

        public Address(
            string street,
            string city,
            string postalCode,
            string country)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
            Country = country;
        }
    }
}
