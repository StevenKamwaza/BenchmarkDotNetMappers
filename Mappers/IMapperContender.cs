using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Mappers;

/// <summary>
/// One mapping library under test. Do all configuration in the constructor, so that only
/// <see cref="Map"/> is measured.
/// </summary>
public interface IMapperContender
{
    /// <summary>How the library works, e.g. "Source generator". Shown in the README.</summary>
    string Approach { get; }

    /// <summary>NuGet package id, or null when there is no package (hand-written code).</summary>
    string? Package { get; }

    UserDto Map(User user);
}
