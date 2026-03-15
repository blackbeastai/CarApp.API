using Microsoft.Data.Sqlite;

namespace CarApp.Infrastructure.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Initialize()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var sql = @"
                CREATE TABLE IF NOT EXISTS Brand (
                    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name    TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS CarClass (
                    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name    TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Users (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username    TEXT NOT NULL UNIQUE,
                    Password    TEXT NOT NULL,
                    Role        TEXT NOT NULL DEFAULT 'User'
                );

                CREATE TABLE IF NOT EXISTS CarModel (
                    Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
                    BrandId              INTEGER NOT NULL REFERENCES Brand(Id),
                    ClassId              INTEGER NOT NULL REFERENCES CarClass(Id),
                    ModelName            TEXT NOT NULL,
                    ModelCode            TEXT NOT NULL UNIQUE,
                    Description          TEXT,
                    Features             TEXT,
                    Price                REAL NOT NULL,
                    DateOfManufacturing  TEXT NOT NULL,
                    IsActive             INTEGER NOT NULL DEFAULT 1,
                    SortOrder            INTEGER NOT NULL DEFAULT 0,
                    CreatedAt            TEXT NOT NULL DEFAULT (datetime('now'))
                );

                CREATE TABLE IF NOT EXISTS CarModelImage (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    CarModelId  INTEGER NOT NULL REFERENCES CarModel(Id),
                    FileName    TEXT NOT NULL,
                    FilePath    TEXT NOT NULL,
                    IsDefault   INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Salesman (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name            TEXT NOT NULL,
                    LastYearSales   REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS CommissionConfig (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    BrandId         INTEGER NOT NULL REFERENCES Brand(Id),
                    ClassId         INTEGER NOT NULL REFERENCES CarClass(Id),
                    FixedAmount     REAL NOT NULL,
                    PriceThreshold  REAL NOT NULL,
                    ClassPercent    REAL NOT NULL
                );

                CREATE TABLE IF NOT EXISTS SalesRecord (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    SalesmanId  INTEGER NOT NULL REFERENCES Salesman(Id),
                    BrandId     INTEGER NOT NULL REFERENCES Brand(Id),
                    ClassId     INTEGER NOT NULL REFERENCES CarClass(Id),
                    UnitsSold   INTEGER NOT NULL,
                    ModelPrice  REAL NOT NULL
                );
            ";

            // Run all CREATE TABLE statements
            using var cmd = new SqliteCommand(sql, connection);
            cmd.ExecuteNonQuery();

            // Seed only if empty
            SeedData(connection);
        }


        private void SeedData(SqliteConnection connection)
        {
            // Check if already seeded
            using var check = new SqliteCommand(
                "SELECT COUNT(*) FROM Brand", connection);
            var count = Convert.ToInt32(check.ExecuteScalar());
            if (count > 0) return;

            // Seed Brands
            new SqliteCommand(@"
        INSERT INTO Brand (Name) VALUES 
            ('Audi'), ('Jaguar'), ('Land Rover'), ('Renault');",
                connection).ExecuteNonQuery();

            // Seed Classes
            new SqliteCommand(@"
        INSERT INTO CarClass (Name) VALUES 
            ('A-Class'), ('B-Class'), ('C-Class');",
                connection).ExecuteNonQuery();

            // Seed Users — use parameters to avoid $ breaking the SQL
            var adminHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var userHash = BCrypt.Net.BCrypt.HashPassword("password123");

            var adminCmd = new SqliteCommand(@"
        INSERT INTO Users (Username, Password, Role) 
        VALUES (@Username, @Password, @Role)", connection);
            adminCmd.Parameters.AddWithValue("@Username", "admin");
            adminCmd.Parameters.AddWithValue("@Password", adminHash);
            adminCmd.Parameters.AddWithValue("@Role", "Admin");
            adminCmd.ExecuteNonQuery();

            var userCmd = new SqliteCommand(@"
        INSERT INTO Users (Username, Password, Role) 
        VALUES (@Username, @Password, @Role)", connection);
            userCmd.Parameters.AddWithValue("@Username", "user1");
            userCmd.Parameters.AddWithValue("@Password", userHash);
            userCmd.Parameters.AddWithValue("@Role", "User");
            userCmd.ExecuteNonQuery();

            // Seed Salesmen
            new SqliteCommand(@"
        INSERT INTO Salesman (Name, LastYearSales) VALUES
            ('John Smith',      490000),
            ('Richard Porter',  1000000),
            ('Tony Grid',       650000);",
                connection).ExecuteNonQuery();

            // Seed Commission Config
            new SqliteCommand(@"
        INSERT INTO CommissionConfig 
            (BrandId, ClassId, FixedAmount, PriceThreshold, ClassPercent) 
        VALUES
            (1, 1, 800,  25000, 0.08),
            (1, 2, 800,  25000, 0.06),
            (1, 3, 800,  25000, 0.04),
            (2, 1, 750,  35000, 0.06),
            (2, 2, 750,  35000, 0.05),
            (2, 3, 750,  35000, 0.03),
            (3, 1, 850,  30000, 0.07),
            (3, 2, 850,  30000, 0.05),
            (3, 3, 850,  30000, 0.04),
            (4, 1, 400,  20000, 0.05),
            (4, 2, 400,  20000, 0.03),
            (4, 3, 400,  20000, 0.02);",
                connection).ExecuteNonQuery();

            // Seed Sales Records
            new SqliteCommand(@"
        INSERT INTO SalesRecord 
            (SalesmanId, BrandId, ClassId, UnitsSold, ModelPrice) 
        VALUES
            (1, 1, 1, 1, 30000), (1, 1, 2, 2, 30000),
            (1, 1, 3, 3, 30000),
            (1, 2, 1, 3, 40000), (1, 2, 2, 4, 40000),
            (1, 2, 3, 6, 40000),
            (1, 3, 2, 2, 35000), (1, 3, 3, 1, 35000),
            (1, 4, 1, 6, 22000), (1, 4, 2, 2, 22000),
            (1, 4, 3, 1, 22000),
            (2, 2, 1, 5, 40000), (2, 2, 2, 4, 40000),
            (2, 2, 3, 2, 40000),
            (2, 3, 1, 5, 35000), (2, 3, 2, 2, 35000),
            (2, 3, 3, 1, 35000),
            (2, 4, 1, 3, 22000), (2, 4, 2, 2, 22000),
            (2, 4, 3, 1, 22000),
            (3, 1, 1, 4, 30000), (3, 1, 2, 2, 30000),
            (3, 2, 1, 2, 40000), (3, 2, 2, 7, 40000),
            (3, 2, 3, 1, 40000),
            (3, 3, 1, 1, 35000), (3, 3, 2, 2, 35000),
            (3, 3, 3, 3, 35000),
            (3, 4, 1, 6, 22000), (3, 4, 2, 3, 22000),
            (3, 4, 3, 1, 22000);",
                connection).ExecuteNonQuery();
        }
    }
}
