namespace IMS.Data.Models
{
    public sealed class User : AuditableEntity
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly Dob { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        //single role per user applied
        public Role? Role { get; set; } 
        public int RoleId { get; set; }
        public Tenant? Tenant { get; set; }
        public int? TenantId { get; set; } //Platform Admin has TenantId = null
        public string Password { get; set; } = string.Empty;
        //public DateTime CreatedAt { get; set; }
        public ICollection<Order> Orders = new List<Order>();
    }
}
