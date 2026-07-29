using AutoMapper;
using IMS.Data.Models;
using IMS.DTOs.Order;
using IMS.DTOs.Product;
using IMS.DTOs.Supplier;
using IMS.DTOs.Tenant;
using IMS.DTOs.User;

namespace IMS.Mappings
{
    public sealed class DtoToEntityProfile : Profile
    {
        public DtoToEntityProfile()
        {
            // UserCreateDto → User
            CreateMap<UserCreateDto, User>()
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // UserUpdateDto → User
            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // SupplierCreateDto → Supplier
            CreateMap<SupplierCreateDto, Supplier>()
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForMember(dest => dest.SupplierId, opt => opt.Ignore());

            // SupplierUpdateDto → Supplier
            CreateMap<SupplierUpdateDto, Supplier>()
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForMember(dest => dest.SupplierId, opt => opt.Ignore());

            // ProductCreateDto → Product
            CreateMap<ProductCreateDto, Product>()
                .ForMember(dest => dest.Supplier, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.ProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // ProductUpdateDto → Product
            CreateMap<ProductUpdateDto, Product>()
                .ForMember(dest => dest.Supplier, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.ProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // TenantCreateDto -> Tenant
            CreateMap<TenantCreateDto, Tenant>()
                .ForMember(dest => dest.TenantId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdateByUserid, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

            // TenantUpdateDto -> Tenant
            CreateMap<TenantUpdateDto, Tenant>()
                .ForMember(dest => dest.TenantId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdateByUserid, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        }
    }
}
