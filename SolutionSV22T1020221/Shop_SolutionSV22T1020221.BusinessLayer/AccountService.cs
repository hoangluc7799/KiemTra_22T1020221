using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.DataLayer.SQL;
using SolutionSV22T1020221.Model.Account;

namespace SolutionSV22T1020221.BusinessLayer
{
    public static class AccountService
    {
        // SỬA: Thêm dấu ? để cho phép null trước khi Initialize được gọi
        private static IAccountRepository? _accountDB;

        public static void Initialize(string connectionString)
        {
            _accountDB = new AccountRepository(connectionString);
        }

        public static UserAccount? Authorize(string email, string password)
        {
            return _accountDB?.Authorize(email, password);
        }

        // ĐỔI TÊN: Thành 'Add' để khớp với lỗi Controller đang báo thiếu
        public static int Add(UserAccount data)
        {
            return _accountDB?.Add(data) ?? 0;
        }

        // ĐỔI TÊN: Thành 'Get' để khớp với lỗi Controller đang báo thiếu
        public static UserAccount? Get(string email)
        {
            return _accountDB?.Get(email);
        }

        public static bool Update(UserAccount data, string newPassword)
        {
            return _accountDB?.Update(data, newPassword) ?? false;
        }

        public static bool ChangePassword(string email, string oldPass, string newPass)
        {
            return _accountDB?.ChangePassword(email, oldPass, newPass) ?? false;
        }
    }
}