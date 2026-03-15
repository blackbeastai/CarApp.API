using CarApp.Domain.Entities;

namespace CarApp.Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}
