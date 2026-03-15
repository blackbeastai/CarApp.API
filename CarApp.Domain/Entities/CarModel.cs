namespace CarApp.Domain.Entities
{
    public class CarModel
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public int ClassId { get; set; }
        public string ModelName { get; set; } = null!;
        public string ModelCode { get; set; } = null!;
        public string? Description { get; set; }
        public string? Features { get; set; }
        public decimal Price { get; set; }
        public DateTime DateOfManufacturing { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        // Joined fields (populated from query)
        public string? BrandName { get; set; }
        public string? ClassName { get; set; }
        public string? DefaultImagePath { get; set; }
        public List<CarModelImage> Images { get; set; } = new();
    }
}
