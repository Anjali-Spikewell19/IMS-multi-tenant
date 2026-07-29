namespace IMS.Data.Models
{
    public sealed class Product : AuditableEntity
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        //public DateTime CreatedAt { get; set; }
        public Supplier? Supplier { get; set; }
        public int SupplierId { get; set; }
        public Tenant? Tenant { get; set; }
        public int? TenantId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); 
    }
}
