using AutoMapper;
using Project.Application.DTOs.Cart;
using Project.Application.DTOs.Category;
using Project.Application.DTOs.Order;
using Project.Application.DTOs.Product;
using Project.Application.DTOs.PromoCode;
using Project.Domain.Entities;

namespace Project.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Category mappings
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.SubCategories, opt => opt.MapFrom(src => src.SubCategories));

        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));

        CreateMap<ProductImage, ProductImageDto>();

        // Cart mappings
        CreateMap<Cart, CartDto>()
            .ForMember(dest => dest.AppliedPromoCode, opt => opt.MapFrom(src => src.AppliedPromoCode != null ? src.AppliedPromoCode.Code : null))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<CartItem, CartItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.LineTotal));

        // Order mappings
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.PaymentStatus.ToString()))
            .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod.ToString()))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.LineTotal));

        // PromoCode mappings
        CreateMap<PromoCode, PromoCodeDto>();
    }
}
