using CarApp.Domain.Entities;
using CarApp.Application.Interfaces.Repositories;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CarApp.Infrastructure.Repositories
{
    public class CarModelRepository : ICarModelRepository
    {
        private readonly string _connStr;
        public CarModelRepository(string connStr)
        {
            _connStr = connStr;
        }
        private SqliteConnection GetConnection() => new SqliteConnection(_connStr);

        public async Task<IEnumerable<CarModel>> GetAllAsync(string? searchName, string? searchCode)
        {
            using var conn = GetConnection();

            var sql = @"SELECT cm.Id, cm.BrandId, b.Name AS BrandName, cm.ClassId, c.Name AS ClassName, 
                        cm.ModelName, cm.ModelCode, cm.Description, cm.Features, cm.Price, 
                        cm.DateOfManufacturing, cm.IsActive, cm.SortOrder,
                        (SELECT FilePath FROM CarModelImage 
                         WHERE CarModelId = cm.Id AND IsDefault = 1 
                         LIMIT 1) AS DefaultImagePath
                    FROM CarModel cm
                    INNER JOIN Brand b ON cm.BrandId = b.Id
                    INNER JOIN CarClass c ON cm.ClassId = c.Id
                    WHERE 1=1 
                     AND (@SearchName IS NULL OR 
                           cm.ModelName LIKE '%' || @SearchName || '%')
                     AND (@SearchCode IS NULL OR 
                           cm.ModelCode LIKE '%' || @SearchCode || '%')
                    ORDER BY cm.DateOfManufacturing DESC, cm.SortOrder ASC";

            var results = await conn.QueryAsync<CarModel>(sql, new
            {
                SearchName = searchName,
                SearchCode = searchCode
            });

            return results;
        }
        public async Task<CarModel?> GetByIdAsync(int id)
        {
            using var conn = GetConnection();

            var sql = @"
            SELECT 
                cm.Id, cm.BrandId, b.Name AS BrandName,
                cm.ClassId, c.Name AS ClassName,
                cm.ModelName, cm.ModelCode, cm.Description,
                cm.Features, cm.Price, cm.DateOfManufacturing,
                cm.IsActive, cm.SortOrder
            FROM CarModel cm
            JOIN Brand b ON b.Id = cm.BrandId
            JOIN CarClass c ON c.Id = cm.ClassId
            WHERE cm.Id = @Id";

            var model = await conn.QueryFirstOrDefaultAsync<CarModel>(
                sql, new { Id = id });

            if (model is null) return null;

            // Load images separately
            var imgSql = @"
            SELECT Id, CarModelId, FileName, FilePath, IsDefault 
            FROM CarModelImage 
            WHERE CarModelId = @CarModelId";

            var images = await conn.QueryAsync<CarModelImage>(
                imgSql, new { CarModelId = id });

            model.Images = images.ToList();
            model.DefaultImagePath = model.Images
                .FirstOrDefault(i => i.IsDefault)?.FilePath;

            return model;
        }
        public async Task<int> CreateAsync(CarModel dto)
        {
            using var conn = GetConnection();
            var sql = @"
        INSERT INTO CarModel 
            (BrandId, ClassId, ModelName, ModelCode, Description,
             Features, Price, DateOfManufacturing, IsActive, SortOrder)
        VALUES 
            (@BrandId, @ClassId, @ModelName, @ModelCode, @Description,
             @Features, @Price, @DateOfManufacturing, @IsActive, @SortOrder);
        SELECT last_insert_rowid();";

            var newId = await conn.ExecuteScalarAsync<int>(sql, dto);
            return newId;
        }

        public async Task<bool> UpdateAsync(int id, CarModel dto)
        {
            using var conn = GetConnection();

            var sql = @"
            UPDATE CarModel SET
                BrandId             = @BrandId,
                ClassId             = @ClassId,
                ModelName           = @ModelName,
                ModelCode           = @ModelCode,
                Description         = @Description,
                Features            = @Features,
                Price               = @Price,
                DateOfManufacturing = @DateOfManufacturing,
                IsActive            = @IsActive,
                SortOrder           = @SortOrder
            WHERE Id = @Id";

            var rows = await conn.ExecuteAsync(sql, new
            {
                dto.BrandId,
                dto.ClassId,
                dto.ModelName,
                dto.ModelCode,
                dto.Description,
                dto.Features,
                dto.Price,
                dto.DateOfManufacturing,
                dto.IsActive,
                dto.SortOrder,
                Id = id
            });

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            var rows = await conn.ExecuteAsync(
                "DELETE FROM CarModel WHERE Id = @Id", new { Id = id });
            return rows > 0;
        }

        public async Task AddImageAsync(CarModelImage image)
        {
            using var conn = GetConnection();

            var sql = @"
            INSERT INTO CarModelImage 
                (CarModelId, FileName, FilePath, IsDefault)
            VALUES 
                (@CarModelId, @FileName, @FilePath, @IsDefault)";

            await conn.ExecuteAsync(sql, image);
        }

        public async Task<IEnumerable<CarModelImage>> GetImagesAsync(
            int carModelId)
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<CarModelImage>(
                "SELECT * FROM CarModelImage WHERE CarModelId = @CarModelId",
                new { CarModelId = carModelId });
        }

        public async Task SetDefaultImageAsync(int carModelId, int imageId)
        {
            using var conn = GetConnection();

            // Clear existing default first
            await conn.ExecuteAsync(
                @"UPDATE CarModelImage 
              SET IsDefault = 0 WHERE CarModelId = @CarModelId",
                new { CarModelId = carModelId });

            // Set new default
            await conn.ExecuteAsync(
                @"UPDATE CarModelImage 
              SET IsDefault = 1 WHERE Id = @Id",
                new { Id = imageId });
        }
    }
}
