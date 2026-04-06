using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Catalog;
using SolutionSV22T1020221.Models.Common;
using System.Data;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class CategoryRepository : BaseRepository, ICategoryRepository
    {
        public CategoryRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Category>> ListAsync(PaginationSearchInput input)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var sql = @"SELECT *, COUNT(*) OVER() AS TotalRows
                            FROM Categories
                            WHERE (@SearchValue = '' OR CategoryName LIKE @SearchValue)
                            ORDER BY CategoryName
                            OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY";

                var parameters = new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    Page = input.Page,
                    PageSize = input.PageSize
                };

                var data = (await connection.QueryAsync<Category>(sql, parameters)).ToList();
                int totalRows = data.Count > 0 ? data[0].TotalRows : 0;

                return new PagedResult<Category>
                {
                    Page = input.Page,
                    PageSize = input.PageSize,
                    RowCount = totalRows,
                    DataItems = data
                };
            }
        }

        public async Task<Category?> GetAsync(int categoryID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Categories WHERE CategoryID = @CategoryID";
                return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { CategoryID = categoryID });
            }
        }

        public async Task<int> AddAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO Categories(CategoryName, Description) 
                            VALUES(@CategoryName, @Description);
                            SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Categories SET CategoryName = @CategoryName, Description = @Description 
                            WHERE CategoryID = @CategoryID";
                return await connection.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> DeleteAsync(int categoryID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Categories WHERE CategoryID = @CategoryID";
                return await connection.ExecuteAsync(sql, new { CategoryID = categoryID }) > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int categoryID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Products WHERE CategoryID = @CategoryID) THEN 1 ELSE 0 END";
                return await connection.ExecuteScalarAsync<bool>(sql, new { CategoryID = categoryID });
            }
        }
    }
}