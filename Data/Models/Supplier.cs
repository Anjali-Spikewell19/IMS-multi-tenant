namespace IMS.Data.Models
{
    public sealed class Supplier : AuditableEntity
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public Tenant? Tenant { get; set; }
        public int? TenantId { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
