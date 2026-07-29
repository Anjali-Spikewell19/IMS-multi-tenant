using AutoMapper;
using IMS.Data.Repositories.Interfaces;
using IMS.DTOs.Tenant;
using IMS.Services.Interfaces;
using IMS.Exceptions;
using IMS.Data.Models;

namespace IMS.Services
{
    public sealed class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public TenantService(
            ITenantRepository tenantRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork
        )
        {
            _tenantRepository = tenantRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TenantResponseDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var tenants = await _tenantRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<TenantResponseDto>>( tenants);
        }

        public async Task<TenantResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Tenant with id {id} not found");
            return _mapper.Map<TenantResponseDto>(tenant);
        }

        public async Task<TenantResponseDto> CreateAsync(TenantCreateDto dto, CancellationToken cancellationToken)
        {
            if(await _tenantRepository.EmailExistsAsync(dto.Email, null, cancellationToken))
            {
                throw new ConflictException("Shop with this mail already exists");
            }
            if(await _tenantRepository.CompanyNameExistsAsync(dto.CompanyName, cancellationToken))
            {
                throw new ConflictException("Company name must be unique");
            }
            var tenant = _mapper.Map<Tenant>(dto);
            tenant.CreatedAt = DateTime.UtcNow;
            await _tenantRepository.AddAsync(tenant, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<TenantResponseDto>(tenant);
        }

        public async Task<TenantResponseDto> UpdateAsync(int id, TenantUpdateDto dto, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Tenant with id {id} not found");
            if (await _tenantRepository.EmailExistsAsync(dto.Email, null, cancellationToken))
            {
                throw new ConflictException("Shop with this mail already exists");
            }
            _mapper.Map(dto, tenant);
            tenant.UpdatedAt = DateTime.UtcNow;
           
            _tenantRepository.Update(tenant);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<TenantResponseDto>(tenant);
        }


        public async Task ActivateAsync(int id, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Tenant with id {id} not found");

            if (tenant.IsActive)
                return;

            tenant.IsActive = true;
            tenant.UpdatedAt = DateTime.UtcNow;

            _tenantRepository.Update(tenant);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeactivateAsync(int id, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Tenant with id {id} not found");

            if (!tenant.IsActive)
                return;

            tenant.IsActive = false;
            tenant.UpdatedAt = DateTime.UtcNow;

            _tenantRepository.Update(tenant);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
