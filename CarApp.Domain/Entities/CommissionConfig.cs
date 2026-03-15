namespace CarApp.Domain.Entities
{
    public class CommissionConfig 
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public int ClassId { get; set; }
        public decimal FixedAmount { get; set; }
        public decimal PriceThreshold { get; set; }
        public decimal ClassPercent { get; set; }
    }
}
