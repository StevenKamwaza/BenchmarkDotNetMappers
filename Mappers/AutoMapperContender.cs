using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using TwinifyBenchmarks.Models;
using TwinifyBenchmarks.Profiles;

namespace TwinifyBenchmarks.Mappers;

public sealed class AutoMapperContender : IMapperContender
{
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<AutoMapperUserProfile>(),
        NullLoggerFactory.Instance).CreateMapper();

    public string Approach => "Compiled expressions";

    public string? Package => "AutoMapper";

    public UserDto Map(User user) => _mapper.Map<UserDto>(user);
}
