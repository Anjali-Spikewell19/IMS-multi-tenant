using AutoMapper;
using IMS.DTOs.Supplier;
using IMS.Services.Interfaces;
using IMS.Exceptions;
using IMS.Data.Repositories.Interfaces;
using IMS.Data.Models;

namespace IMS.Services
{
    public sealed class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public SupplierService(
            ISupplierRepository supplierRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork
        )
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SupplierResponseDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var suppliers = await _supplierRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<SupplierResponseDto>>(suppliers);
        }

        public async Task<SupplierResponseDto> GetByIdAsync(int supplierId, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
                ?? throw new NotFoundException($"Supplier wuth {supplierId} not found.") ;
            return _mapper.Map<SupplierResponseDto>(supplier);
        }

        public async Task<SupplierResponseDto> CreateAsync(SupplierCreateDto dto, CancellationToken cancellationToken)
        {
            if(await _supplierRepository.EmailExistsAsync(dto.Email, null, cancellationToken))
            {
                throw new ConflictException("Supplier email already exists.");
            }
            var supplier = _mapper.Map<Supplier>(dto);
            supplier.CreatedAt = DateTime.UtcNow;
            await _supplierRepository.AddAsync(supplier, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<SupplierResponseDto>(supplier);
        }

        public async Task<SupplierResponseDto> UpdateAsync(int supplierId, int actingUserId, SupplierUpdateDto dto, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
                ?? throw new NotFoundException($"Supplier with {supplierId} not exists.");
            if(await _supplierRepository.EmailExistsAsync(dto.Email, supplierId, cancellationToken))
            {
                throw new ConflictException("Supplier email already exists.");
            }
            _mapper.Map(dto, supplier);

            supplier.UpdatedAt = DateTime.UtcNow;
            supplier.UpdateByUserid = actingUserId;
            _supplierRepository.Update(supplier);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<SupplierResponseDto>(supplier);
        }

        public async Task DeleteAsync(int supplierId, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
                ?? throw new NotFoundException($"Supplier with {supplierId} not exists.");
            _supplierRepository.Remove(supplier);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
