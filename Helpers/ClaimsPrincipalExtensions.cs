using System.Security.Claims;

namespace IMS.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetTenantId(this ClaimsPrincipal user)
        {
            var tenantId = user.FindFirst("TenantId")?.Value;
            if (!int.TryParse(tenantId, out var id))
                throw new UnauthorizedAccessException("Tenant id claim is missing");
            return id;
        }
    }
}
