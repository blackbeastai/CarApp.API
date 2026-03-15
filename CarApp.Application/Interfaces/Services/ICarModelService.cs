
using CarApp.Application.DTOs;

namespace CarApp.Application.Interfaces.Services
{
    public interface ICarModelService
    {
        Task<List<CarModelDto>> GetAllAsync(string? searchName, string? searchCode);
        Task<CarModelDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateCarModelDto dto);
        Task<bool> UpdateAsync(int id,CreateCarModelDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UploadImageAsync(int carModelId, List<ImageUploadDto> images);
    }
}
