using AutoMapper;
using CarApp.Application.Mappings;
using CarApp.Domain.Entities;

namespace CarApp.Application.DTOs
{
    public class CreateCarModelDto: IMapFrom<CarModel>
    {
        public int BrandId { get; set; }
        public int ClassId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string ModelCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Features { get; set; }
        public decimal Price { get; set; }
        public DateTime DateOfManufacturing { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public void Mapping(Profile profile)
        {
            // We need BOTH directions
            profile.CreateMap<CarModel, CreateCarModelDto>();
            profile.CreateMap<CreateCarModelDto, CarModel>();
        }
    }
}
