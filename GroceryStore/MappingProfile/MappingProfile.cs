using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;

namespace GroceryStore.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<Brand, BrandDto>();
            CreateMap<CreateBrandDto, Brand>();
            CreateMap<UpdateBrandDto, Brand>();

            
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.BrandName,
                    opt => opt.MapFrom(src => src.Brand.Name));

            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            
            CreateMap<User, UserDto>();
            CreateMap<RegisterUserDto, User>();

            
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.Product.Price));

            
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src =>
                        src.CartItems.Sum(x => x.Quantity * x.Product.Price)));

            
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name));

            
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
