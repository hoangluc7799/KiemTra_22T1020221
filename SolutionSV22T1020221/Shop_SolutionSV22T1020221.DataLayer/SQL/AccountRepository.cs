using Dapper;
using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.Model.Account;
using System.Data;

namespace SolutionSV22T1020221.DataLayer.SQL
{
    public class AccountRepository : BaseRepository, IAccountRepository
    {
        public AccountRepository(string connectionString) : base(connectionString) { }

        // 1. Đăng nhập: Lấy đầy đủ thông tin kể cả Province
        public UserAccount? Authorize(string email, string password)
        {
            using (var cn = GetConnection())
            {
                // Dùng AS FullName để Map vào thuộc tính FullName trong Model
                string sql = @"SELECT CustomerID, Email, CustomerName AS FullName, 
                                      Phone, Address, Province, Password 
                               FROM Customers 
                               WHERE Email = @email AND Password = @password";
                return cn.QueryFirstOrDefault<UserAccount>(sql, new { email, password });
            }
        }

        // 2. Thêm mới tài khoản (Nếu cần dùng cho đăng ký)
        public int Add(UserAccount data)
        {
            using (var cn = GetConnection())
            {
                // Thêm cột ContactName vào danh sách INSERT
                string sql = @"INSERT INTO Customers(CustomerName, ContactName, Email, Password, Phone, Address, Province)
                       VALUES(@FullName, @FullName, @Email, @Password, @Phone, @Address, @Province);
                       SELECT CAST(SCOPE_IDENTITY() as int);";

                // Dapper sẽ tự mapping các thuộc tính từ đối tượng 'data' vào các tham số @
                return cn.ExecuteScalar<int>(sql, data);
            }
        }

        // 3. Lấy thông tin chi tiết qua Email
        public UserAccount? Get(string email)
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT CustomerID, Email, CustomerName AS FullName, 
                                      Phone, Address, Province, Password 
                               FROM Customers WHERE Email = @email";
                return cn.QueryFirstOrDefault<UserAccount>(sql, new { email });
            }
        }

        // 4. Cập nhật hồ sơ: Đã sửa tên cột CustomerName và thêm Province
        public bool Update(UserAccount data, string newPassword)
        {
            using (var cn = GetConnection())
            {
                // SQL UPDATE phải dùng đúng tên cột trong DB (CustomerName)
                string sql = @"UPDATE Customers 
                               SET CustomerName = @FullName, 
                                   Phone = @Phone, 
                                   Address = @Address,
                                   Province = @Province";

                // Nếu có pass mới thì mới cộng chuỗi SQL cập nhật Password
                if (!string.IsNullOrEmpty(newPassword))
                {
                    sql += ", Password = @Password";
                }

                sql += " WHERE Email = @Email";

                var parameters = new
                {
                    FullName = data.FullName,
                    Phone = data.Phone,
                    Address = data.Address,
                    Province = data.Province,
                    Password = newPassword, // Pass này đã được hash ở Controller
                    Email = data.Email
                };

                return cn.Execute(sql, parameters) > 0;
            }
        }

        // 5. Đổi mật khẩu riêng biệt
        public bool ChangePassword(string email, string oldPassword, string newPassword)
        {
            using (var cn = GetConnection())
            {
                string sql = @"UPDATE Customers 
                               SET Password = @newPassword 
                               WHERE Email = @email AND Password = @oldPassword";

                var result = cn.Execute(sql, new { email, oldPassword, newPassword });
                return result > 0;
            }
        }
    }
}