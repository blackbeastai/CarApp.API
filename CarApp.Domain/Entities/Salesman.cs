namespace CarApp.Domain.Entities
{
    public class Salesman
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal LastYearSales { get; set; }
    }
}
