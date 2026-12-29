using BenchmarkDotNet.Attributes;
using TwinifyBenchmarks.Mappers;
using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks;

/// <summary>
/// Runs every mapper in <see cref="MapperRegistry"/> through the same scenarios: a single
/// User -&gt; UserDto map (flattened Address, computed members, nested collections), and 1,000 of them.
/// </summary>
[MemoryDiagnoser]
public class MapperBenchmarks
{
    private const int BulkSize = 1_000;

    private IMapperContender _mapper = null!;
    private User _user = null!;
    private List<User> _users = null!;

    public static IEnumerable<string> MapperNames => MapperRegistry.Names;

    [ParamsSource(nameof(MapperNames))]
    public string Mapper { get; set; } = "";

    [GlobalSetup]
    public void Setup()
    {
        _mapper = MapperRegistry.Create(Mapper);
        _user = TestData.BuildUser(1);
        _users = TestData.BuildUsers(BulkSize);
    }

    [Benchmark]
    public UserDto SingleUser() => _mapper.Map(_user);

    [Benchmark]
    public List<UserDto> ThousandUsers()
    {
        var result = new List<UserDto>(_users.Count);
        foreach (var user in _users)
        {
            result.Add(_mapper.Map(user));
        }

        return result;
    }
}
