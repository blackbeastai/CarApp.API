using AutoMapper;
using CarApp.Application.Mappings;
using CarApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp.Application.DTOs
{
    public class ImageUploadDto : IMapFrom<CarModelImage>
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public void Mapping(Profile profile)
        {
            profile.CreateMap<CarModelImage, ImageUploadDto>();
            profile.CreateMap<ImageUploadDto, CarModelImage>();
        }
    }
}
