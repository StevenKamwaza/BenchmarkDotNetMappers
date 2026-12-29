using Mapster;
using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Mappers;

public sealed class MapsterContender : IMapperContender
{
    private readonly TypeAdapterConfig _config = new();

    public MapsterContender()
    {
        _config.NewConfig<OrderItem, OrderItemDto>();

        _config.NewConfig<Order, OrderDto>()
            .Map(d => d.Total, s => ComputedValues.Total(s));

        _config.NewConfig<User, UserDto>()
            .Map(d => d.FullName, s => ComputedValues.FullName(s))
            .Map(d => d.AddressCity, s => s.Address.City);

        _config.Compile();
    }

    public string Approach => "Compiled expressions";

    public string? Package => "Mapster";

    public UserDto Map(User user) => user.Adapt<UserDto>(_config);
}
