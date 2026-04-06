using Microsoft.Data.SqlClient;
using System.Data;

namespace SolutionSV22T1020221.DataLayer.SQL
{
    public abstract class BaseRepository
    {
        protected string _connectionString;
        public BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Hàm tạo kết nối đến SQL Server
        protected IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}