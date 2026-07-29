namespace IMS.Data.Models
{
    public class Tenant : AuditableEntity
    {
        public int TenantId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<User> Users { get; set; } = [];
        public ICollection<Product> Products { get; set; } = [];
        public ICollection<Supplier> Suppliers { get; set; } = [];
        public ICollection<Order> Orders { get; set; } = [];
    }
}
