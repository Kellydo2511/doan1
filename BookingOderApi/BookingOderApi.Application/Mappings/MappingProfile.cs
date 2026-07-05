using AutoMapper;
using BookingOderApi.Application.DTOs.Auth;
using BookingOderApi.Application.DTOs.Categories;
using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.DTOs.Payments;
using BookingOderApi.Application.DTOs.Products;
using BookingOderApi.Application.DTOs.Users;
using BookingOderApi.Domain.Entities;

namespace BookingOderApi.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name));

        CreateMap<User, UserManagementDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name));

        CreateMap<Category, CategoryDto>();

        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<OrderDetail, OrderDetailDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderDetails));

        CreateMap<Payment, PaymentDto>()
            .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => src.PaidAt ?? src.CreatedAt))
            .ForMember(dest => dest.Method, opt => opt.MapFrom(src => src.PaymentMethod.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.OrderCode, opt => opt.MapFrom(src => src.Order.OrderCode));
    }
}
