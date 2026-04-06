using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.DataLayer.SQL;
using SolutionSV22T1020221.Model.Account;

namespace SolutionSV22T1020221.BusinessLayer
{
    public static class AccountService
    {
        private static IAccountRepository _accountDB;

        public static void Initialize(string connectionString)
        {
            _accountDB = new AccountRepository(connectionString);
        }

        public static UserAccount? Authorize(string email, string password)
        {
            return _accountDB.Authorize(email, password);
        }

        public static bool Register(RegisterVM model)
        {
            // Kiểm tra logic trước khi thêm
            if (model.Password != model.ConfirmPassword) return false;

            var data = new UserAccount()
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password,
                Phone = model.Phone,
                Address = model.Address
            };
            return _accountDB.Add(data) > 0;
        }

        public static UserAccount? GetProfile(string email)
        {
            return _accountDB.Get(email);
        }

        public static bool UpdateProfile(UserAccount data, string newPassword)
        {
            return _accountDB.Update(data, newPassword);
        }

        public static bool ChangePassword(string email, string oldPass, string newPass)
        {
            return _accountDB.ChangePassword(email, oldPass, newPass);
        }


    }
}