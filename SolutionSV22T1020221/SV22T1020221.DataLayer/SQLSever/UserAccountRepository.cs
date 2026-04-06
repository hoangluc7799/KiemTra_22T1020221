using Dapper;
using SolutionSV22T1020221.Models.Security;
using SolutionSV22T1020221.DataLayers.Interfaces;
using System.Data;

namespace SolutionSV22T1020221.DataLayer.SQLServer
{
    public class UserAccountRepository : BaseRepository, IUserAccountRepository
    {
        public UserAccountRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<UserAccount?> AuthorizeAsync(string userName, string hashedPassword)
        {
            using (var connection = CreateConnection())
            {
                // Đổi tên bảng thành Customers và dùng cột Email thay cho UserName
                string sql = @"SELECT 
                            CustomerID as UserId, 
                            Email as UserName, 
                            CustomerName as DisplayName, 
                            Email, 
                            '' as Photo, 
                            '' as RoleNames
                       FROM Customers 
                       WHERE Email = @Email AND Password = @Password AND IsLocked = 0";

                return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new
                {
                    Email = userName,
                    Password = hashedPassword
                });
            }
        }

        public async Task<bool> ChangePassword(string userName, string hashedPassword)
        {
            using (var connection = CreateConnection())
            {
                // Chỉnh sửa SQL: Update bảng Customers dựa trên Email (UserName)
                string sql = @"UPDATE Customers 
                       SET Password = @Password 
                       WHERE Email = @Email";

                int rows = await connection.ExecuteAsync(sql, new
                {
                    Password = hashedPassword,
                    Email = userName
                });
                return rows > 0;
            }
        }
    }
}