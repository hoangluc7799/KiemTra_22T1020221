using SolutionSV22T1020221.Models.Security;

namespace SolutionSV22T1020221.DataLayers.Interfaces
{
    public interface IUserAccountRepository
    {
        // Nhận password đã băm (hashedPassword)
        Task<UserAccount?> AuthorizeAsync(string userName, string hashedPassword);
        Task<bool> ChangePassword(string userName, string hashedPassword);
    }
}