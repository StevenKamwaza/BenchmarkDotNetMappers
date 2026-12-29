using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks;

/// <summary>
/// The computed members, shared by every mapper so that they cost the same for all of them.
/// Writing <c>s.Items.Sum(i => ...)</c> directly in a mapping expression would make the runtime create a
/// new delegate for the inner lambda on every call, which hides the cost of the mapper itself.
/// </summary>
public static class ComputedValues
{
    public static string FullName(User user) => $"{user.FirstName} {user.LastName}";

    public static decimal Total(Order order) => order.Items.Sum(i => i.Price * i.Quantity);
}
