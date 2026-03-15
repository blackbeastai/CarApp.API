using CarApp.Application.Interfaces.Repositories;
using CarApp.Domain.Entities;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CarApp.Infrastructure.Repositories
{
    public class LookupRepository : ILookupRepository
    {
        private readonly string _connStr;
        public LookupRepository(string connStr) => _connStr = connStr;

        public async Task<IEnumerable<Brand>> GetBrandsAsync()
        {
            using var conn = new SqliteConnection(_connStr);
            return await conn.QueryAsync<Brand>("SELECT * FROM Brand");
        }

        public async Task<IEnumerable<CarClass>> GetCarClassesAsync()
        {
            using var conn = new SqliteConnection(_connStr);
            return await conn.QueryAsync<CarClass>("SELECT * FROM CarClass");
        }
    }
}
