using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging;
using TwinifyBenchmarks.Models;
using TwinifyBenchmarks.Profiles;
using AutoMapperLib = AutoMapper;

namespace TwinifyBenchmarks;

/// <summary>
/// Compares Twinify against AutoMapper 14.0.0 (the last MIT-licensed release) across two shapes:
/// a single User -&gt; UserDto map (with one level of nesting for Address, plus a collection of Orders),
/// and a bulk run of 1,000 of the same. [MemoryDiagnoser] reports allocations alongside timing, since
/// allocation count matters as much as raw speed under real load (GC pressure).
/// </summary>
[MemoryDiagnoser]
[RankColumn]
public class MapperBenchmarks
{
    private const int BulkSize = 1_000;

    private Twinify.Mapper _twinifyMapper = null!;
    private AutoMapperLib.IMapper _autoMapper = null!;

    private User _singleUser = null!;
    private List<User> _bulkUsers = null!;

    [GlobalSetup]
    public void Setup()
    {
        _twinifyMapper = new Twinify.Mapper(
            new Twinify.MappingProfile[]
            {
            new TwinifyUserProfile()
            });

        using var loggerFactory = LoggerFactory.Create(builder => { });

        var autoMapperConfig = new AutoMapperLib.MapperConfiguration(
            cfg => cfg.AddProfile<AutoMapperUserProfile>(),
            loggerFactory);

        _autoMapper = autoMapperConfig.CreateMapper();

        _singleUser = BuildUser(1);
        _bulkUsers = Enumerable.Range(1, BulkSize)
            .Select(BuildUser)
            .ToList();
    }

    private static User BuildUser(int seed) => new()
    {
        Id = seed,
        FirstName = $"Ada{seed}",
        LastName = "Lovelace",
        Email = $"ada{seed}@example.com",
        Password = "super-secret",
        Address = new Address { Street = "1 Analytical Engine Way", City = "London", ZipCode = "SW1A 1AA" },
        Orders = new List<Order>
        {
            new()
            {
                Id = seed * 10 + 1,
                OrderDate = DateTime.UtcNow,
                Items = new List<OrderItem>
                {
                    new() { ProductName = "Punch Card", Price = 3.50m, Quantity = 4 },
                    new() { ProductName = "Difference Engine Manual", Price = 12.00m, Quantity = 1 },
                },
            },
            new()
            {
                Id = seed * 10 + 2,
                OrderDate = DateTime.UtcNow,
                Items = new List<OrderItem>
                {
                    new() { ProductName = "Slide Rule", Price = 8.25m, Quantity = 2 },
                },
            },
        },
    };

    // ---- Single object, with nested Address + a collection of Orders ------

    [Benchmark(Baseline = true, Description = "Twinify - single User (nested + collection)")]
    public UserDto Twinify_Single() => _twinifyMapper.Map<UserDto>(_singleUser);

    [Benchmark(Description = "AutoMapper - single User (nested + collection)")]
    public UserDto AutoMapper_Single() => _autoMapper.Map<UserDto>(_singleUser);

    // ---- Bulk: 1,000 users, same shape -------------------------------------

    [Benchmark(Description = "Twinify - 1,000 Users")]
    public List<UserDto> Twinify_Bulk() => _bulkUsers.Select(u => _twinifyMapper.Map<UserDto>(u)).ToList();

    [Benchmark(Description = "AutoMapper - 1,000 Users")]
    public List<UserDto> AutoMapper_Bulk() => _bulkUsers.Select(u => _autoMapper.Map<UserDto>(u)).ToList();
}
