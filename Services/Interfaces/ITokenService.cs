using IMS.Data.Models;

namespace IMS.Services.Interfaces
{
    public interface ITokenService
    {
        (string token, DateTime expiresAtUtc) CreateToken(User user);
    }
}
