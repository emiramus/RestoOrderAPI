using AutoMapper;
using RestoOrderAPI.Application.DTOs.Categories;
using RestoOrderAPI.Application.DTOs.MenuItems;
using RestoOrderAPI.Application.DTOs.Orders;
using RestoOrderAPI.Application.DTOs.Reservations;
using RestoOrderAPI.Application.DTOs.Reviews;
using RestoOrderAPI.Application.DTOs.Users;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        CreateMap<MenuItem, MenuItemDto>()
            .ForMember(
                dest => dest.CategoryName,
                opt => opt.MapFrom(src =>
                    src.Category != null
                        ? src.Category.Name
                        : string.Empty));

        CreateMap<CreateMenuItemDto, MenuItem>();
        CreateMap<UpdateMenuItemDto, MenuItem>();

        CreateMap<Order, OrderDto>();
        CreateMap<CreateOrderDto, Order>();

        CreateMap<Reservation, ReservationDto>();
        CreateMap<CreateReservationDto, Reservation>();
        CreateMap<UpdateReservationDto, Reservation>();

        CreateMap<Review, ReviewDto>();
        CreateMap<CreateReviewDto, Review>();
        CreateMap<UpdateReviewDto, Review>();
    }

}
