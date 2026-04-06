using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.HR;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class EmployeeRepository : BaseRepository, IEmployeeRepository
    {
        public EmployeeRepository(string connectionString) : base(connectionString) { }

        // ================= ADD =================
        public async Task<int> AddAsync(Employee data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO Employees
                            (FullName, BirthDate, Address, Phone, Email, Photo, IsWorking)
                            VALUES
                            (@FullName, @BirthDate, @Address, @Phone, @Email, @Photo, @IsWorking);
                            SELECT CAST(SCOPE_IDENTITY() as int)";

                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        // ================= UPDATE =================
        public async Task<bool> UpdateAsync(Employee data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Employees 
                            SET FullName = @FullName,
                                BirthDate = @BirthDate,
                                Address = @Address,
                                Phone = @Phone,
                                Email = @Email,
                                Photo = @Photo,
                                IsWorking = @IsWorking
                            WHERE EmployeeID = @EmployeeID";

                return await connection.ExecuteAsync(sql, data) > 0;
            }
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";
                return await connection.ExecuteAsync(sql, new { EmployeeID = id }) > 0;
            }
        }

        // ================= GET =================
        public async Task<Employee?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Employees WHERE EmployeeID = @EmployeeID";
                return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { EmployeeID = id });
            }
        }

        // ================= CHECK USED =================
        public async Task<bool> IsUsed(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT CASE 
                                WHEN EXISTS(SELECT 1 FROM Orders WHERE EmployeeID = @EmployeeID) 
                                THEN 1 ELSE 0 END";

                return await connection.ExecuteScalarAsync<bool>(sql, new { EmployeeID = id });
            }
        }

        // ================= LIST + PAGING =================
        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string searchValue = string.IsNullOrWhiteSpace(input.SearchValue)
                    ? ""
                    : $"%{input.SearchValue}%";

                var sql = @"SELECT * FROM Employees
                            WHERE (@SearchValue = '' OR FullName LIKE @SearchValue)
                            ORDER BY FullName
                            OFFSET (@Page - 1) * @PageSize ROWS
                            FETCH NEXT @PageSize ROWS ONLY;

                            SELECT COUNT(*) FROM Employees
                            WHERE (@SearchValue = '' OR FullName LIKE @SearchValue);";

                using (var multi = await connection.QueryMultipleAsync(sql, new
                {
                    SearchValue = searchValue,
                    Page = input.Page,
                    PageSize = input.PageSize
                }))
                {
                    return new PagedResult<Employee>
                    {
                        DataItems = (await multi.ReadAsync<Employee>()).ToList(),
                        RowCount = await multi.ReadFirstAsync<int>(),
                        Page = input.Page,
                        PageSize = input.PageSize
                    };
                }
            }
        }

        // ================= VALIDATE EMAIL =================
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT COUNT(*) 
                            FROM Employees 
                            WHERE Email = @Email AND EmployeeID <> @EmployeeID";

                int count = await connection.ExecuteScalarAsync<int>(sql, new
                {
                    Email = email,
                    EmployeeID = id
                });

                return count == 0;
            }
        }
    }
}