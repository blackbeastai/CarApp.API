using AutoMapper;
using CarApp.Application.DTOs;
using CarApp.Application.Interfaces.Repositories;
using CarApp.Application.Interfaces.Services;
using CarApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp.Application.Services
{
    public class CarModelService : ICarModelService
    {
        private readonly ICarModelRepository _repo;
        private readonly IMapper _mapper;

        public CarModelService(ICarModelRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;

        }

        public async Task<List<CarModelDto>> GetAllAsync(string? searchName, string? searchCode)
        {
            var result= await _repo.GetAllAsync(searchName, searchCode);
            return _mapper.Map<List<CarModelDto>>(result);
        }

        public async Task<CarModelDto?> GetByIdAsync(int id)
        {
            return _mapper.Map<CarModelDto?>(await _repo.GetByIdAsync(id));
        }

        public async Task<int> CreateAsync(CreateCarModelDto dto) 
        {
            var carModel = _mapper.Map<CarModel>(dto);
            return await _repo.CreateAsync(carModel);
        }
        public async Task<bool> UpdateAsync(int id, CreateCarModelDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return false;

            var carModel = _mapper.Map<CarModel>(dto);
            return await _repo.UpdateAsync(id,carModel);

        }
        public async Task<bool> DeleteAsync(int id) 
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return false;

            return await _repo.DeleteAsync(id);
        }

        public async Task<bool> UploadImageAsync(int carModelId, List<ImageUploadDto> images)
        {
            var existing= await _repo.GetByIdAsync(carModelId);
            if (existing is null) return false;

            var existingImages= await _repo.GetImagesAsync(carModelId);

            bool hasDefault= existingImages.Any(i=> i.IsDefault);

            for (int i = 0; i < images.Count; i++) 
            {
                var image = _mapper.Map<CarModelImage>(images[i]);
                image.CarModelId= carModelId;
                image.IsDefault= !hasDefault && i== 0;

                await _repo.AddImageAsync(image);
            }

            return true;
        }


    }
}
