using IMS.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using IMS.DTOs.User;
using IMS.Helpers;
using IMS.Exceptions;
using Microsoft.EntityFrameworkCore;
using IMS.Data.Repositories.Interfaces;
using IMS.Data.Models;

namespace IMS.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRoleRepository _roleRepository;

        public UserService(
        IUserRepository userRepository,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher,
        IUnitOfWork unitOfWork,
        IRoleRepository roleRepository
        )
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _roleRepository = roleRepository;
        }

        public async Task<List<UserResponseDto>> GetAllAsync(int actingUserId, int tenantId, string actingRole, CancellationToken cancellationToken)
        {
            //all users
            if (string.Equals(actingRole, RoleName.Owner, StringComparison.OrdinalIgnoreCase) ||
                (string.Equals(actingRole, RoleName.HR, StringComparison.OrdinalIgnoreCase)))
            {
                var users = await _userRepository.GetAllAsync(tenantId, cancellationToken);

                var userDtos = users.Select(MapAgeToResponse).ToList();
                return userDtos;
            }

            //single user
            else
            {
                var user = await _userRepository.GetByIdAsync(actingUserId, tenantId, cancellationToken);
                if (user == null)
                {
                    return new List<UserResponseDto>();
                }
                return new List<UserResponseDto>
                { MapAgeToResponse(user) };
            }
        }

        public async Task<UserResponseDto> GetByIdAsync(int userId, int tenantId, int actingUserId, string actingRole, CancellationToken cancellationToken)
        {
            if (!string.Equals(actingRole, RoleName.Owner, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(actingRole, RoleName.HR, StringComparison.OrdinalIgnoreCase) &&
            userId != actingUserId)
            {
                throw new UnauthorizedAccessException("You are not authorized to view this user's data.");
            }

            var user = await _userRepository.GetByIdAsync(tenantId, userId, cancellationToken)
                ?? throw new NotFoundException($"User {userId} was not found.");

            return MapAgeToResponse(user);
        }

        public async Task<UserResponseDto> CreateAsync(string actingRole, int tenantId, UserCreateDto dto, CancellationToken cancellationToken)
        {
            if(await _userRepository.EmailExistsAsync(dto.Email, null, cancellationToken))
            {
                throw new ConflictException("Email already exists");
            }
            ValidateRolePermission(actingRole, dto.Role, "create");

            var user = _mapper.Map<User>(dto);
            user.CreatedAt = DateTime.UtcNow;
            user.Password = _passwordHasher.HashPassword(user, dto.Password);

            var role = await _roleRepository.GetByNameAsync(dto.Role, cancellationToken);
            if (role is null)
            {
                throw new ArgumentException($"Role '{dto.Role}' does not exist.");
            }
            user.RoleId = role.RoleId;
            user.TenantId = tenantId;

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapAgeToResponse(user);
        }

        public async Task<UserResponseDto> UpdateAsync(int userId, int tenantId, int actingUserId, string actingRole, UserUpdateDto dto, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, tenantId, cancellationToken)
                ?? throw new NotFoundException($"User with {userId} not found.");

            if(!string.Equals(dto.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Email update is not allowed");
            }


            //user's current role name
            var userRoleName = user.Role?.Name 
                ?? (await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken))?.Name 
                ?? string.Empty;

            if (userId == actingUserId)
            {
                // Self-edit: user can modify own profile but NOT their own role
                if (!string.IsNullOrWhiteSpace(dto.Role)
                    && !string.Equals(dto.Role, userRoleName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException("You cannot change your own role.");
                }

                // Map all updated details
                _mapper.Map(dto, user);
                //Console.WriteLine($"DTO DOB: {dto.Dob}");
                //Console.WriteLine($"Entity DOB: {user.Dob}");

                // Force role to remain the same
                var currentRole = await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken);
                if (currentRole != null)
                {
                    user.Role = currentRole;
                }
            }
            else
            {
                // Admin-edit: Owner/HR editing another user. ONLY allowed to modify the role.
                if (!string.Equals(actingRole, RoleName.Owner, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(actingRole, RoleName.HR, StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException("Only Owner and HR can edit other users.");
                }

                // Do NOT map other fields from DTO. Only update the role if it changed.
                if (!string.Equals(dto.Role, userRoleName, StringComparison.OrdinalIgnoreCase))
                {
                    var newRole = await _roleRepository.GetByNameAsync(dto.Role, cancellationToken);
                    if (newRole is null)
                    {
                        throw new ArgumentException($"Role '{dto.Role}' does not exist.");
                    }

                    // HR can only update the role of Staff (AdminStaff, OperatorStaff, ViewerStaff)
                    if (string.Equals(actingRole, RoleName.HR, StringComparison.OrdinalIgnoreCase))
                    {
                        bool isCurrentRoleStaff = string.Equals(userRoleName, RoleName.AdminStaff, StringComparison.OrdinalIgnoreCase) ||
                                                  string.Equals(userRoleName, RoleName.OperatorStaff, StringComparison.OrdinalIgnoreCase) ||
                                                  string.Equals(userRoleName, RoleName.ViewerStaff, StringComparison.OrdinalIgnoreCase);

                        bool isNewRoleStaff = string.Equals(dto.Role, RoleName.AdminStaff, StringComparison.OrdinalIgnoreCase) ||
                                              string.Equals(dto.Role, RoleName.OperatorStaff, StringComparison.OrdinalIgnoreCase) ||
                                              string.Equals(dto.Role, RoleName.ViewerStaff, StringComparison.OrdinalIgnoreCase);

                        if (!isCurrentRoleStaff || !isNewRoleStaff)
                        {
                            throw new UnauthorizedAccessException("HR can only update the role of Staff (AdminStaff, OperatorStaff, ViewerStaff).");
                        }
                    }

                    user.RoleId = newRole.RoleId;
                    user.Role = newRole;
                }
            }
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdateByUserid = actingUserId;

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Ensure user.Role navigation property is explicitly loaded/populated for DTO mapping
            if (user.Role == null)
            {
                await _userRepository.LoadRoleAsync(user, cancellationToken);
            }

            return MapAgeToResponse(user);
        }

        public async Task DeleteAsync(int userId, int actingUserId, int tenantId, string actingRole, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, tenantId, cancellationToken)
                ?? throw new NotFoundException($"User with {userId} not found.");

            var userRoleName = user.Role?.Name
            ?? (await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken))?.Name
            ?? string.Empty;
            ValidateRolePermission(actingRole, userRoleName, "delete");

            _userRepository.Remove(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        //heplers
        public static void ValidateRolePermission(string actingRole, string targetRole, string action)
        {
            if (string.Equals(actingRole, RoleName.Owner, StringComparison.OrdinalIgnoreCase))
            {
                return; //owner can do everything
            }
            if (string.Equals(actingRole, RoleName.HR, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(actingRole, RoleName.Owner, StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException($"HR cannot {action} Owner type user.");
                }
                return;
            }
            throw new UnauthorizedAccessException($"Only Owner and HR allowed to {action}");
        }

        private static int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            int age = today.Year - dob.Year;

            if (dob > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        private UserResponseDto MapAgeToResponse(User user)
        {
            var userDto = _mapper.Map<UserResponseDto>(user);
            userDto.Age = CalculateAge(user.Dob);
            return userDto;
        }
    }
}
