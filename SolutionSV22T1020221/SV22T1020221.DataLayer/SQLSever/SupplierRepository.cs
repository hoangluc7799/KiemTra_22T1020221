using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Partner;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class SupplierRepository : BaseRepository, IGenericRepository<Supplier>
    {
        public SupplierRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT * FROM Suppliers WHERE (@SearchValue = '' OR SupplierName LIKE @SearchValue)
                            ORDER BY SupplierName OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
                            SELECT COUNT(*) FROM Suppliers WHERE (@SearchValue = '' OR SupplierName LIKE @SearchValue);";
                using (var multi = await cn.QueryMultipleAsync(sql, new { SearchValue = $"%{input.SearchValue}%", Page = input.Page, PageSize = input.PageSize }))
                {
                    return new PagedResult<Supplier>
                    {
                        DataItems = (await multi.ReadAsync<Supplier>()).ToList(),
                        RowCount = await multi.ReadFirstAsync<int>(),
                        PageSize = input.PageSize,
                        Page = input.Page
                    };
                }
            }
        }
        // Các hàm Add, Update, Delete, Get, IsUsed viết tương tự...
        public async Task<Supplier?> GetAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT * FROM Suppliers WHERE SupplierID = @id";
                return await cn.QueryFirstOrDefaultAsync<Supplier>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Supplier data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO Suppliers(SupplierName, ContactName, Province, Address, Phone, Email)
                    VALUES(@SupplierName, @ContactName, @Province, @Address, @Phone, @Email);
                    SELECT SCOPE_IDENTITY();";
                return await cn.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Supplier data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Suppliers 
                    SET SupplierName = @SupplierName, 
                        ContactName = @ContactName, 
                        Province = @Province, 
                        Address = @Address, 
                        Phone = @Phone, 
                        Email = @Email
                    WHERE SupplierID = @SupplierID";
                var result = await cn.ExecuteAsync(sql, data);
                return result > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"DELETE FROM Suppliers WHERE SupplierID = @id";
                var result = await cn.ExecuteAsync(sql, new { id });
                return result > 0;
            }
        }

        public async Task<bool> IsUsed(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                // Kiểm tra xem ID này có tồn tại trong bảng Products (ví dụ) hay không
                var sql = @"SELECT CASE WHEN EXISTS(SELECT 1 FROM Products WHERE SupplierID = @id) 
                           THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END";
                return await cn.ExecuteScalarAsync<bool>(sql, new { id });
            }
        }
    }
}