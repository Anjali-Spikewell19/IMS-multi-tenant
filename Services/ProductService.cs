using AutoMapper;
using IMS.DTOs.Product;
using IMS.Services.Interfaces;
using IMS.Exceptions;
using IMS.Data.Repositories.Interfaces;
using IMS.Data.Models;

namespace IMS.Services
{
    public sealed class ProductService : IProductService
    {
        IProductRepository _productRepository;
        ISupplierRepository _supplierRepository;
        IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public ProductService
        (
            IProductRepository productRepository,
            ISupplierRepository supplierRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork
        )
        {
            _productRepository = productRepository;
            _supplierRepository = supplierRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<List<ProductResponseDto>> GetAllAsync(int tenantId, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<ProductResponseDto>>(products);
        }

        public async Task<ProductResponseDto> GetByIdAsync(int productId, int tenantId, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
                ?? throw new NotFoundException($"Product with {productId} not found") ;
            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task<ProductResponseDto> CreateAsync(int tenantId, ProductCreateDto dto, CancellationToken cancellationToken)
        {
            if(dto.Price <= 0)
            {
                throw new InvalidOperationException("Product price can't be <= 0");
            }
            if(dto.QuantityInStock <= 0)
            {
                throw new InvalidOperationException("Quantity can't be <= 0");
            }
            var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId, cancellationToken)
                ?? throw new NotFoundException($"Supplier with {dto.SupplierId} not found.");
            var product = _mapper.Map<Product>(dto);
            product.CreatedAt = DateTime.UtcNow;
            product.Supplier = supplier;

            await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task<ProductResponseDto> UpdateAsync(int productId, int tenantId, int actingUserId, ProductUpdateDto dto, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
                ?? throw new NotFoundException($"Product with {productId} not found.");

            if (dto.Price <= 0)
            {
                throw new InvalidOperationException("Product price can't be <= 0");
            }
            if (dto.QuantityInStock < 0)
            {
                throw new InvalidOperationException("Quantity can't be lesser than 0");
            }
            var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId, cancellationToken)
                ?? throw new NotFoundException($"Supplier with {dto.SupplierId} not found.");

            _mapper.Map(dto, product);
            product.SupplierId = supplier.SupplierId;
            product.UpdatedAt = DateTime.UtcNow;
            product.UpdateByUserid = actingUserId;

            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var refreshed = await _productRepository.GetByIdWithSupplierAsync(productId, cancellationToken)
                ?? throw new NotFoundException($"Product with {productId} not found");
            return _mapper.Map<ProductResponseDto>(refreshed);
        }

        public async Task DeleteAsync(int productId, int tenantId, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
                ?? throw new NotFoundException($"Product with {productId} not found.");
            _productRepository.Remove(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
