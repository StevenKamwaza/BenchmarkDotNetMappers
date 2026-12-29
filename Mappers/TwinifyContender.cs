using TwinifyBenchmarks.Models;
using TwinifyBenchmarks.Profiles;

namespace TwinifyBenchmarks.Mappers;

public sealed class TwinifyContender : IMapperContender
{
    private readonly Twinify.IMapper _mapper = new Twinify.Mapper([new TwinifyUserProfile()]);

    public string Approach => "Compiled expressions";

    public string? Package => "Twinify";

    public UserDto Map(User user) => _mapper.Map<UserDto>(user);
}
