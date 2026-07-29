using IMS.Data.Models;
using IMS.Data.Repositories.Interfaces;
using IMS.DTOs.Auth;
using IMS.Exceptions;
using IMS.Helpers;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace IMS.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        // In-memory store for reset tokens (email -> hashedToken, expiresAtUtc)
        private static readonly Dictionary<string, (string HashedToken, DateTime ExpiresAtUtc, string Purpose)> _resetTokens = new(StringComparer.OrdinalIgnoreCase);

        public AuthService(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IOtpRepository otpRepository,
        IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
            _otpRepository = otpRepository;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
            if (user is null)
            {
                throw new UnauthorizedAccessException("Inavlid email or password.");
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Inavlid email or password.");
            }

            var (token, expiresAtUtc) = _tokenService.CreateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAtUtc = expiresAtUtc,
                UserId = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}",
                Role = user.Role?.Name ?? string.Empty
            };
        }

        public async Task SignUpAsync(SignUpRequestDto dto, CancellationToken cancellationToken)
        {
            // Check if email already registered
            var existingUser = await _userRepository.EmailExistsAsync(dto.Email, null, cancellationToken);

            if (existingUser)
            {
                throw new ConflictException("An account with this email already exists. Please login instead.");
            }

            // Invalidate any previous OTPs for this email
            await _otpRepository.InvalidateAllForEmailAsync(dto.Email, "Join", cancellationToken);

            // Generate 6-digit OTP
            var otp = GenerateOtp();
            var otpHash = HashOtp(otp);

            var otpEntry = new OtpEntry
            {
                Email = dto.Email.ToLower(),
                CodeHash = otpHash,
                Purpose = "Join",
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otpEntry, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Send OTP via email
            await _emailService.SendOtpAsync(dto.Email, otp, "Join", cancellationToken);
        }


        public async Task<VerifyOtpResponseDto> VerifyOtpAsync(VerifyOtpRequestDto dto, CancellationToken cancellationToken)
        {
            var otpEntry = await _otpRepository.GetLatestValidAsync(dto.Email, dto.Purpose, cancellationToken);
            if(otpEntry is null)
            {
                throw new UnauthorizedAccessException("OTP is invalid/expired. Please request a new one");
            }

            //verify the otp hash
            var inputHash = HashOtp(dto.Otp);
            if(!string.Equals(inputHash, otpEntry.CodeHash, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Invalid OTP code");
            }

            //marking otp as used
            otpEntry.IsUsed = true;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            //generate a short-lived reset token
            var resetToken = GenerateResetToken();
            var hashedResetToken = HashOtp(resetToken);

            lock(_resetTokens)
            {
                _resetTokens[dto.Email.ToLower()] = (hashedResetToken, DateTime.UtcNow.AddMinutes(10), dto.Purpose);
            }

            return new VerifyOtpResponseDto
            {
                Email = dto.Email,
                ResetToken = resetToken
            };
        }

        public async Task<AuthResponseDto> SetPasswordAsync(SetPasswordRequestDto dto, CancellationToken cancellationToken)
        {
            //validate reset token
            ValidateResetToken(dto.Email, dto.ResetToken, "Join");
            //ensure email not already registered
            var exisitinguser = await _userRepository.EmailExistsAsync(dto.Email, null,cancellationToken);
            if (exisitinguser)
            {
                throw new ConflictException("An account with this email already exists.");
            }

            //create user with ViewerStaff role initially
            var viewerRole = await _roleRepository.GetByNameAsync(RoleName.ViewerStaff, cancellationToken)
                ?? throw new InvalidOperationException("Viewer staff role not found. Database may not be seeded.");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Dob = dto.Dob,
                Gender = dto.Gender,
                Address = dto.Address,
                Phone = dto.Phone,
                Email = dto.Email.ToLower(),
                RoleId = viewerRole.RoleId,
                CreatedAt = DateTime.UtcNow
            };
            user.Password = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            //consume reset token
            ConsumeResetToken(dto.Email);

            //reload with role for token generation
            await _userRepository.LoadRoleAsync(user, cancellationToken);

            //auto-login: return JWT
            var (token, expiresAtUtc) = _tokenService.CreateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAtUtc = expiresAtUtc,
                UserId = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}",
                Role = user.Role?.Name ?? string.Empty
            };
        }

        public async Task ForgotPasswordAsync(ForgotPasswordRequestDto dto, CancellationToken cancellationToken)
        {
            //check if user exists
            var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
            if(user is null)
            {
                return; 
            }

            //invalidate previous otps
            await _otpRepository.InvalidateAllForEmailAsync(dto.Email, "ForgotPassword", cancellationToken);

            //generate otp
            var otp = GenerateOtp();
            var otpHash = HashOtp(otp);

            var otpEntry = new OtpEntry
            {
                Email = dto.Email,
                CodeHash = otpHash,
                Purpose = "ForgotPassword",
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otpEntry, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            //send otp
            await _emailService.SendOtpAsync(dto.Email, otp, "ForgotPassword", cancellationToken);
        }

        public async Task ResetPasswordAsync(ResetPasswordRequestDto dto, CancellationToken cancellationToken)
        {
            //validate reset token
            ValidateResetToken(dto.Email, dto.ResetToken, "ForgotPassword");

            var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken)
                ?? throw new NotFoundException("User with this email doesn't exists.");

            //update password
            user.Password = _passwordHasher.HashPassword(user, dto.Password);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            //consume reset token
            ConsumeResetToken(dto.Email);
        }

        //helper methods
        private static string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }

        private static string GenerateResetToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(bytes);
        }

        private static string HashOtp(string otp)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(otp);
            var hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }

        private static void ValidateResetToken(string email, string resetToken, string expectedPurpose)
        {
            lock (_resetTokens)
            {
                if (!_resetTokens.TryGetValue(email.ToLower(), out var stored))
                {
                    throw new UnauthorizedAccessException("Invalid or expired reset token. Please verify OTP again.");
                }

                if (stored.ExpiresAtUtc < DateTime.UtcNow)
                {
                    _resetTokens.Remove(email.ToLower());
                    throw new UnauthorizedAccessException("Reset token has expired. Please verify OTP again.");
                }

                if (!string.Equals(stored.Purpose, expectedPurpose, StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException("Invalid reset token purpose.");
                }

                var inputHash = HashOtp(resetToken);
                if (!string.Equals(stored.HashedToken, inputHash, StringComparison.Ordinal))
                {
                    throw new UnauthorizedAccessException("Invalid reset token.");
                }
            }
        }

        private static void ConsumeResetToken(string email)
        {
            lock (_resetTokens)
            {
                _resetTokens.Remove(email.ToLower());
            }
        }

    }
}
