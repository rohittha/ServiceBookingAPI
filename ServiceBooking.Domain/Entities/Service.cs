using ServiceBooking.Domain.ValueObjects;

namespace ServiceBooking.Domain.Entities;

public class Service
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public decimal Price { get; private set; }
    public Duration Duration { get; private set; } = null!;

    // EF Core Constructor
    private Service() { }

    internal Service(string name, string description, decimal price, Duration duration)
    {
        Id = Guid.NewGuid().ToString();
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
        if (price < 0) throw new ArgumentException("Price cannot be negative.");

        Name = name;
        Description = description;
        Price = price;
        Duration = duration;
    }

    // Reconstitute converts the integer minutes back into the Duration Value Object
    public static Service Reconstitute(string id, string name, decimal price, int durationMinutes)
    {
        return new Service
        {
            Id = id,
            Name = name,
            Price = price,
            Duration = Duration.FromMinutes(durationMinutes)
        };
    }

    // Example of domain logic: Updating price
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0) throw new ArgumentException("Price cannot be negative.");
        Price = newPrice;
    }
}