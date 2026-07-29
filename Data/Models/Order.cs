namespace IMS.Data.Models
{
    public sealed class Order : AuditableEntity
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotAmount { get; set; }
        public User? User { get; set; }
        public int UserId { get; set; }
        public Tenant? Tenant { get; set; }
        public int? TenantId { get; set; }
        public ICollection<OrderItem> OrderItems = new List<OrderItem>();

    }
}
