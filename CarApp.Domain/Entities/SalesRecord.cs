namespace CarApp.Domain.Entities
{
    public class SalesRecord
    {
        public int Id { get; set; }
        public int SalesmanId { get; set; }
        public int BrandId { get; set; }
        public int ClassId { get; set; }
        public int UnitsSold { get; set; }
        public decimal ModelPrice { get; set; }

        // Joined fields
        public string? BrandName { get; set; }
        public string? ClassName { get; set; }
        public string? SalesmanName { get; set; }
    }
}
