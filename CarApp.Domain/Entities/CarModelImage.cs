namespace CarApp.Domain.Entities
{
    public class CarModelImage
    {
        public int Id { get; set; }
        public int CarModelId { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public bool IsDefault { get; set; }
    }
}
