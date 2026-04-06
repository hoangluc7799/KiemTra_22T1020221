using SolutionSV22T1020221.Model.Account;

namespace SolutionSV22T1020221.DataLayer.Interface
{
    public interface IAccountRepository
    {
        UserAccount? Authorize(string email, string password);
        int Add(UserAccount data);
        UserAccount? Get(string email);

        // Chỉ khai báo tên hàm, không viết { code } ở đây
        bool Update(UserAccount data, string newPassword);

        bool ChangePassword(string email, string oldPassword, string newPassword);
    }
}