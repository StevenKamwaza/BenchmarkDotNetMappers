using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Mappers;

/// <summary>
/// Plain C#, no library. This is the baseline for the ratios, and defines the correct output that
/// every other mapper is verified against.
/// </summary>
public sealed class HandWrittenContender : IMapperContender
{
    public string Approach => "Plain C#";

    public string? Package => null;

    public UserDto Map(User user)
    {
        var orders = new List<OrderDto>(user.Orders.Count);
        foreach (var order in user.Orders)
        {
            orders.Add(MapOrder(order));
        }

        return new UserDto
        {
            Id = user.Id,
            FullName = ComputedValues.FullName(user),
            Email = user.Email,
            AddressCity = user.Address.City,
            Orders = orders,
        };
    }

    private static OrderDto MapOrder(Order order)
    {
        var items = new List<OrderItemDto>(order.Items.Count);
        foreach (var item in order.Items)
        {
            items.Add(new OrderItemDto
            {
                ProductName = item.ProductName,
                Price = item.Price,
                Quantity = item.Quantity,
            });
        }

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Total = ComputedValues.Total(order),
            Items = items,
        };
    }
}
