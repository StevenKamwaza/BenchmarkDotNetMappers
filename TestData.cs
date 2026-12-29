using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks;

/// <summary>Deterministic input, shared by the benchmarks and the correctness check.</summary>
public static class TestData
{
    private static readonly DateTime OrderDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static List<User> BuildUsers(int count) => Enumerable.Range(1, count).Select(BuildUser).ToList();

    public static User BuildUser(int seed) => new()
    {
        Id = seed,
        FirstName = $"Ada{seed}",
        LastName = "Lovelace",
        Email = $"ada{seed}@example.com",
        Password = "super-secret",
        Address = new Address { Street = "1 Analytical Engine Way", City = "London", ZipCode = "SW1A 1AA" },
        Orders =
        [
            new()
            {
                Id = seed * 10 + 1,
                OrderDate = OrderDate,
                Items =
                [
                    new() { ProductName = "Punch Card", Price = 3.50m, Quantity = 4 },
                    new() { ProductName = "Difference Engine Manual", Price = 12.00m, Quantity = 1 },
                ],
            },
            new()
            {
                Id = seed * 10 + 2,
                OrderDate = OrderDate,
                Items =
                [
                    new() { ProductName = "Slide Rule", Price = 8.25m, Quantity = 2 },
                ],
            },
        ],
    };
}
