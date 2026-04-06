using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SolutionSV22T1020221.DataLayer.SQLServer
{
    public abstract class BaseRepository
    {
        protected readonly string _connectionString;

        // Nhận trực tiếp chuỗi string, không cần IConfiguration nữa
        protected BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}