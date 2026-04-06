using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Partner;
using System.Data;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT * FROM Customers 
                            WHERE (@SearchValue = '' OR CustomerName LIKE @SearchValue OR ContactName LIKE @SearchValue)
                            ORDER BY CustomerName 
                            OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

                            SELECT COUNT(*) FROM Customers 
                            WHERE (@SearchValue = '' OR CustomerName LIKE @SearchValue OR ContactName LIKE @SearchValue);";

                using (var multi = await cn.QueryMultipleAsync(sql, new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    Page = input.Page,
                    PageSize = input.PageSize
                }))
                {
                    return new PagedResult<Customer>
                    {
                        DataItems = (await multi.ReadAsync<Customer>()).ToList(),
                        RowCount = await multi.ReadFirstAsync<int>(),
                        PageSize = input.PageSize,
                        Page = input.Page
                    };
                }
            }
        }

        public async Task<Customer?> GetAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                return await cn.QueryFirstOrDefaultAsync<Customer>("SELECT * FROM Customers WHERE CustomerID = @id", new { id });
            }
        }

        public async Task<int> AddAsync(Customer data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO Customers(CustomerName, ContactName, Province, Address, Phone, Email, IsLocked)
                            VALUES(@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @IsLocked);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await cn.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Customer data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Customers 
                            SET CustomerName=@CustomerName, ContactName=@ContactName, Province=@Province, 
                                Address=@Address, Phone=@Phone, Email=@Email, IsLocked=@IsLocked 
                            WHERE CustomerID=@CustomerID";
                return await cn.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                return await cn.ExecuteAsync("DELETE FROM Customers WHERE CustomerID=@id", new { id }) > 0;
            }
        }

        public async Task<bool> IsUsed(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT CASE WHEN EXISTS (SELECT 1 FROM Orders WHERE CustomerID=@id) THEN 1 ELSE 0 END";
                return await cn.ExecuteScalarAsync<bool>(sql, new { id });
            }
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                // Trả về true nếu KHÔNG có ai khác dùng email này
                var sql = "SELECT COUNT(*) FROM Customers WHERE Email=@email AND CustomerID <> @id";
                int count = await cn.ExecuteScalarAsync<int>(sql, new { email, id });
                return count == 0;
            }
        }
    }
}