using System.Text.Json;
using TwinifyBenchmarks.Mappers;

namespace TwinifyBenchmarks;

/// <summary>
/// Checks that every mapper produces the same output as the hand-written code. A mapper that skips
/// work would otherwise look fast.
/// </summary>
public static class Verification
{
    public static bool Run()
    {
        var user = TestData.BuildUser(1);
        var expected = JsonSerializer.Serialize(MapperRegistry.Create(MapperRegistry.Baseline).Map(user));
        var allCorrect = true;

        foreach (var name in MapperRegistry.Names)
        {
            string actual;
            try
            {
                actual = JsonSerializer.Serialize(MapperRegistry.Create(name).Map(user));
            }
            catch (Exception ex)
            {
                actual = ex.ToString();
            }

            var correct = actual == expected;
            allCorrect &= correct;
            Console.WriteLine($"{(correct ? "ok  " : "FAIL")}  {name}");

            if (!correct)
            {
                Console.WriteLine($"  expected: {expected}");
                Console.WriteLine($"  actual:   {actual}");
            }
        }

        return allCorrect;
    }
}
