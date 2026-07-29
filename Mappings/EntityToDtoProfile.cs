using AutoMapper;
using IMS.Data.Models;
using IMS.DTOs.Order;
using IMS.DTOs.Product;
using IMS.DTOs.Supplier;
using IMS.DTOs.Tenant;
using IMS.DTOs.User;

namespace IMS.Mappings
{
    public sealed class EntityToDtoProfile : Profile
    {
        public EntityToDtoProfile()
        {
            // User → UserResponseDto
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Age, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : string.Empty));

            // Supplier → SupplierResponseDto
            CreateMap<Supplier, SupplierResponseDto>();

            // Product → ProductResponseDto
            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.SupplierName : string.Empty));

            // OrderItem → OrderItemResponseDto
            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.ProductName : string.Empty));

            // Order → OrderResponseDto
            CreateMap<Order, OrderResponseDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotAmount))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : string.Empty));

            // Tenant -> TenantResponseDto
            CreateMap<Tenant, TenantResponseDto>();
        }
    }

}
