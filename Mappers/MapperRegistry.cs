namespace TwinifyBenchmarks.Mappers;

/// <summary>
/// Every mapper in the comparison. Adding a line here is all it takes to include a mapper in the
/// benchmarks, the correctness check and the README.
/// </summary>
public static class MapperRegistry
{
    public const string Baseline = "Hand-written";

    private static readonly Dictionary<string, Func<IMapperContender>> Factories = new()
    {
        [Baseline] = () => new HandWrittenContender(),
        ["AutoMapper"] = () => new AutoMapperContender(),
        ["Mapperly"] = () => new MapperlyContender(),
        ["Mapster"] = () => new MapsterContender(),
        ["Twinify"] = () => new TwinifyContender(),
    };

    public static IReadOnlyCollection<string> Names => Factories.Keys;

    public static IMapperContender Create(string name) => Factories[name]();
}
