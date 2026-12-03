using System;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;
using storage.Models;

namespace storage.Repositories
{
    public class Db
    {
        private readonly string _connectionString;

        public Db(string dbFileName)
        {
            _connectionString = $"Data Source={dbFileName};";
        }

        public DbResult<ProductRow> GetAllProducts()
        {
            try
            {
                const string sql = """
                    SELECT Code, Name, Brand, Category, Price, Quantity
                    FROM v_ProductDetails
                    ORDER BY Id;
                    """;

                using SqliteConnection connection = new SqliteConnection(_connectionString);
                var list = connection.Query<ProductRow>(sql).ToList();
                return DbResult<ProductRow>.Ok(list);
            }
            catch (Exception ex)
            {
                return DbResult<ProductRow>.Fail($"Ошибка при чтении списка: {ex.Message}");
            }
        }

        public DbResult<ProductRow> GetSortedProducts(string sortField, bool descending)
        {
            try
            {
                string column = sortField.ToLower() switch
                {
                    "name" => "Name",
                    "brand" => "Brand",
                    "category" => "Category",
                    "price" => "Price",
                    "quantity" => "Quantity",
                    _ => "Code"
                };

                string direction = descending ? "DESC" : "ASC";
                string sql = $"""
                    SELECT Code, Name, Brand, Category, Price, Quantity
                    FROM v_ProductDetails
                    ORDER BY {column} {direction};
                    """;

                using SqliteConnection connection = new SqliteConnection(_connectionString);
                var list = connection.Query<ProductRow>(sql).ToList();
                return DbResult<ProductRow>.Ok(list);
            }
            catch (Exception ex)
            {
                return DbResult<ProductRow>.Fail($"Ошибка при сортировке: {ex.Message}");
            }
        }

        public DbResult<ProductRow> GetByCategory(string categoryName)
        {
            try
            {
                const string sql = """
                    SELECT Code, Name, Brand, Category, Price, Quantity
                    FROM v_ProductDetails
                    WHERE LOWER(Category) = LOWER(@category)
                    ORDER BY Name;
                    """;

                using SqliteConnection connection = new SqliteConnection(_connectionString);
                var list = connection.Query<ProductRow>(sql, new { category = categoryName }).ToList();
                return DbResult<ProductRow>.Ok(list);
            }
            catch (Exception ex)
            {
                return DbResult<ProductRow>.Fail($"Ошибка при фильтрации: {ex.Message}");
            }
        }

        public DbResult<ProductRow> SearchProducts(string searchText)
        {
            try
            {
                const string sql = """
                    SELECT Code, Name, Brand, Category, Price, Quantity
                    FROM v_ProductDetails
                    WHERE LOWER(Name) LIKE LOWER(@pattern) OR LOWER(Brand) LIKE LOWER(@pattern)
                    ORDER BY Name;
                    """;

                using SqliteConnection connection = new SqliteConnection(_connectionString);
                var list = connection.Query<ProductRow>(sql, new { pattern = $"%{searchText}%" }).ToList();
                return DbResult<ProductRow>.Ok(list);
            }
            catch (Exception ex)
            {
                return DbResult<ProductRow>.Fail($"Ошибка при поиске: {ex.Message}");
            }
        }

        public DbResult<CatSummary> GetCategorySummary()
        {
            try
            {
                const string sql = """
                    SELECT Category, ItemsCount, TotalQuantity, TotalValue
                    FROM v_CategorySummary
                    ORDER BY TotalValue DESC;
                    """;

                using SqliteConnection connection = new SqliteConnection(_connectionString);
                var list = connection.Query<CatSummary>(sql).ToList();
                return DbResult<CatSummary>.Ok(list);
            }
            catch (Exception ex)
            {
                return DbResult<CatSummary>.Fail($"Ошибка при формировании сводки: {ex.Message}");
            }
        }
    }
}
