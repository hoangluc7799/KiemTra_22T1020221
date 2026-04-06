using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.DataDictionary; // Chứa class Province

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class ProvinceRepository : BaseRepository, IDataDictionaryRepository<Province>
    {
        public ProvinceRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Province>> ListAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Truy vấn lấy toàn bộ Tỉnh/Thành từ bảng Provinces trong CSDL
                var sql = "SELECT * FROM Provinces ORDER BY ProvinceName";
                var result = await connection.QueryAsync<Province>(sql);
                return result.ToList();
            }
        }
    }
}