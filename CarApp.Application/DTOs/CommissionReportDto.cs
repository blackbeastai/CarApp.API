namespace CarApp.Application.DTOs
{
    public class CommissionReportDto
    {
        public string SalesmanName { get; set; } = string.Empty;
        public decimal TotalSalesAmount { get; set; }
        public decimal FixedCommission { get; set; }
        public decimal ClassCommission { get; set; }
        public decimal BonusCommission { get; set; }
        public decimal TotalCommission { get; set; }
        public List<CommissionLineDto> Lines { get; set; } = new();
    }

    public class CommissionLineDto
    {
        public string BrandName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public int UnitsSold { get; set; }
        public decimal ModelPrice { get; set; }
        public decimal FixedCommission { get; set; }
        public decimal ClassCommission { get; set; }
        public decimal LineTotal { get; set; }
    }
}
