using IMS.DTOs.Auth;

namespace IMS.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>Login here</summary>
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken);

        /// <summary>Sign-up: Sends an otp in email for new registration</summary>
        Task SignUpAsync(SignUpRequestDto dto, CancellationToken cancellationToken);

        /// <summary>Verifies the OTP and returns a short-lived reset token</summary>
        Task<VerifyOtpResponseDto> VerifyOtpAsync(VerifyOtpRequestDto dto, CancellationToken cancellationToken);

        /// <summary>Complete registration: By setting up the password and creating user account</summary>
        Task<AuthResponseDto> SetPasswordAsync(SetPasswordRequestDto dto, CancellationToken cancellationToken);

        /// <summary>Forgot password: sends an OTP to registered email</summary>
        Task ForgotPasswordAsync(ForgotPasswordRequestDto dto, CancellationToken cancellationToken);

        /// <summary>Reset the password after forgot password</summary>
        Task ResetPasswordAsync(ResetPasswordRequestDto dto, CancellationToken cancellationToken);
    }
}
