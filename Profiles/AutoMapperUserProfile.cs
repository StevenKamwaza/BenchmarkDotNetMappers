using AutoMapper;
using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Profiles;

public sealed class AutoMapperUserProfile : Profile
{
    public AutoMapperUserProfile()
    {
        CreateMap<OrderItem, OrderItemDto>();

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Total, opt => opt.MapFrom(s => ComputedValues.Total(s)));

        CreateMap<User, UserDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => ComputedValues.FullName(s)))
            .ForMember(d => d.AddressCity, opt => opt.MapFrom(s => s.Address.City))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Email));
    }
}
