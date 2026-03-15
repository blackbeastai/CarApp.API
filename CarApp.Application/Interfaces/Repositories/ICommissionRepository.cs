using CarApp.Domain.Entities;

namespace CarApp.Application.Interfaces.Repositories
{
    public interface ICommissionRepository
    {
        Task<IEnumerable<Salesman>> GetAllSalesmenAsync();
        Task<IEnumerable<SalesRecord>> GetSalesRecordsAsync(int salesmanId);
        Task<IEnumerable<CommissionConfig>> GetCommissionConfigsAsync();
    }
}
