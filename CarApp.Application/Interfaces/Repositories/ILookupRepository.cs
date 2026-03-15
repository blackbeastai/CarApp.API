using CarApp.Domain.Entities;

namespace CarApp.Application.Interfaces.Repositories
{
    public interface ILookupRepository
    {
        Task<IEnumerable<Brand>> GetBrandsAsync();
        Task<IEnumerable<CarClass>> GetCarClassesAsync();
    }
}
