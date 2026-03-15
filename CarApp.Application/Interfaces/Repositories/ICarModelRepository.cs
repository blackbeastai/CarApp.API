using CarApp.Domain.Entities;

namespace CarApp.Application.Interfaces.Repositories
{
    public interface ICarModelRepository
    {
        Task<IEnumerable<CarModel>> GetAllAsync(string? searchName, string? searchCode);
        Task<CarModel?> GetByIdAsync(int id);
        Task<int> CreateAsync(CarModel dto);
        Task<bool> UpdateAsync(int id, CarModel dto);
        Task<bool> DeleteAsync(int id);
        Task AddImageAsync(CarModelImage image);
        Task<IEnumerable<CarModelImage>> GetImagesAsync(int carModelId);
        Task SetDefaultImageAsync(int carModelId, int imageId);
    }
}
