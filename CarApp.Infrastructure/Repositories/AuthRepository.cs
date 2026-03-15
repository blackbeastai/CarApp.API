using CarApp.Domain.Entities;
using CarApp.Application.Interfaces.Repositories;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CarApp.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly string _connStr;
        public AuthRepository(string connStr) => _connStr = connStr;

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var conn = new SqliteConnection(_connStr);
            var sql = @"
                    SELECT 
                        Id, 
                        Username, 
                        Password, 
                        Role 
                    FROM Users 
                    WHERE Username = @Username";

            return await conn.QueryFirstOrDefaultAsync<User>(
                sql, new { Username = username });
        }
    }
}
