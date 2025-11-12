using ErrorOr;
using Resume.Domain.Common.ValueObject;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.ValueObjects;

public sealed class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string Country { get; }

    private Address() { }

    private Address(string street, string city, string country)
    {
        Street = street;
        City = city;
        Country = country;
    }

    public static ErrorOr<Address> Create(string street, string city, string country)
    {
        if (string.IsNullOrWhiteSpace(street))
            return DomainErrors.Resume.AddressStreetIsEmpty;

        if (string.IsNullOrWhiteSpace(city))
            return DomainErrors.Resume.AddressCityIsEmpty;

        if (string.IsNullOrWhiteSpace(country))
            return DomainErrors.Resume.AddressCountryIsEmpty;

        return new Address(street, city, country);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return Country;
    }

    public override string ToString() => $"{Street}, {City}, {Country}";
}
