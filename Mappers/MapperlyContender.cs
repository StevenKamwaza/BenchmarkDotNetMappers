using Riok.Mapperly.Abstractions;
using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Mappers;

public sealed class MapperlyContender : IMapperContender
{
    private readonly MapperlyUserMapper _mapper = new();

    public string Approach => "Source generator";

    public string? Package => "Riok.Mapperly";

    public UserDto Map(User user) => _mapper.Map(user);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MapperlyUserMapper
{
    [MapPropertyFromSource(nameof(UserDto.FullName), Use = nameof(GetFullName))]
    [MapProperty([nameof(User.Address), nameof(Address.City)], [nameof(UserDto.AddressCity)])]
    public partial UserDto Map(User user);

    [MapPropertyFromSource(nameof(OrderDto.Total), Use = nameof(GetTotal))]
    private partial OrderDto MapOrder(Order order);

    private static string GetFullName(User user) => ComputedValues.FullName(user);

    private static decimal GetTotal(Order order) => ComputedValues.Total(order);
}
