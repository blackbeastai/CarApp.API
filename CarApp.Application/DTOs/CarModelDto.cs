using AutoMapper;
using CarApp.Application.Mappings;
using CarApp.Domain.Entities;

namespace CarApp.Application.DTOs
{
    public class CarModelDto : IMapFrom<CarModel>
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string ModelCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Features { get; set; }
        public decimal Price { get; set; }
        public DateTime DateOfManufacturing { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public string? DefaultImagePath { get; set; }
        public List<CarModelImageDto> Images { get; set; } = new();
        public void Mapping(Profile profile)
        {
            profile.CreateMap<CarModel, CarModelDto>()
                .ForMember(dest => dest.BrandName,
                    opt => opt.MapFrom(src =>
                        src.BrandName ?? string.Empty))
                .ForMember(dest => dest.ClassName,
                    opt => opt.MapFrom(src =>
                        src.ClassName ?? string.Empty))
                .ForMember(dest => dest.Images,
                    opt => opt.Ignore()); // Images loaded separately
        }
    }

    public class CarModelImageDto : IMapFrom<CarModelImage>
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }
}
