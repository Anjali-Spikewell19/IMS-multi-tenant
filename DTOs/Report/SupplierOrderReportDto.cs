namespace IMS.DTOs.Report
{
    public class SupplierOrderReportDto
    {
        public string SupplierName { get; set; } = string.Empty;
        public int TotalQuantityOrdered { get; set; } 
        public decimal TotalOrderValue { get; set; }
    }
}
