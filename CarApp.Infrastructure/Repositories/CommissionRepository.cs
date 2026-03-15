using CarApp.Domain.Entities;
using CarApp.Application.Interfaces.Repositories;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CarApp.Infrastructure.Repositories
{
    public class CommissionRepository : ICommissionRepository
    {
        private readonly string _connStr;
        public CommissionRepository(string connStr) => _connStr = connStr;

        private SqliteConnection GetConnection() =>
            new SqliteConnection(_connStr);

        public async Task<IEnumerable<Salesman>> GetAllSalesmenAsync()
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<Salesman>(
                "SELECT * FROM Salesman");
        }

        public async Task<IEnumerable<SalesRecord>> GetSalesRecordsAsync(
            int salesmanId)
        {
            using var conn = GetConnection();

            var sql = @"
            SELECT 
                sr.Id, sr.SalesmanId, sr.BrandId, sr.ClassId,
                sr.UnitsSold, sr.ModelPrice,
                b.Name AS BrandName,
                c.Name AS ClassName,
                s.Name AS SalesmanName
            FROM SalesRecord sr
            JOIN Brand b    ON b.Id = sr.BrandId
            JOIN CarClass c ON c.Id = sr.ClassId
            JOIN Salesman s ON s.Id = sr.SalesmanId
            WHERE sr.SalesmanId = @SalesmanId";

            return await conn.QueryAsync<SalesRecord>(sql,
                new { SalesmanId = salesmanId });
        }

        public async Task<IEnumerable<CommissionConfig>>
            GetCommissionConfigsAsync()
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<CommissionConfig>(
                "SELECT * FROM CommissionConfig");
        }
    }
}
