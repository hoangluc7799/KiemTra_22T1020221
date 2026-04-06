using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Partner;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class ShipperRepository : BaseRepository, IGenericRepository<Shipper>
    {
        public ShipperRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                // SQL gồm 2 câu lệnh: 1 lấy dữ liệu trang, 1 lấy tổng số dòng
                var sql = @"SELECT * FROM Shippers 
                            WHERE (@SearchValue = '' OR ShipperName LIKE @SearchValue)
                            ORDER BY ShipperName 
                            OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

                            SELECT COUNT(*) FROM Shippers 
                            WHERE (@SearchValue = '' OR ShipperName LIKE @SearchValue);";

                using (var multi = await cn.QueryMultipleAsync(sql, new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    Page = input.Page,
                    PageSize = input.PageSize
                }))
                {
                    return new PagedResult<Shipper>
                    {
                        // Đọc tập kết quả thứ nhất (Danh sách Shipper)
                        DataItems = (await multi.ReadAsync<Shipper>()).ToList(),
                        // Đọc tập kết quả thứ hai (Tổng số dòng)
                        RowCount = await multi.ReadFirstAsync<int>(),
                        PageSize = input.PageSize,
                        Page = input.Page
                    };
                }
            }
        }
        public async Task<Shipper?> GetAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Shippers WHERE ShipperID = @id";
                return await cn.QueryFirstOrDefaultAsync<Shipper>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Shipper data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO Shippers(ShipperName, Phone)
                    VALUES(@ShipperName, @Phone);
                    SELECT SCOPE_IDENTITY();";
                return await cn.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Shipper data)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE Shippers 
                    SET ShipperName = @ShipperName, Phone = @Phone 
                    WHERE ShipperID = @ShipperID";
                return await cn.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Shippers WHERE ShipperID = @id";
                return await cn.ExecuteAsync(sql, new { id }) > 0;
            }
        }

        public async Task<bool> IsUsed(int id)
        {
            using (var cn = new SqlConnection(_connectionString))
            {
                
                var sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Orders WHERE ShipperID = @id) THEN 1 ELSE 0 END";
                return await cn.ExecuteScalarAsync<bool>(sql, new { id });
            }
        }
    }
}