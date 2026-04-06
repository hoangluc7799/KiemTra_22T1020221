namespace SolutionSV22T1020221.Model.Account
{
    public class UserProfileVM
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = ""; // Chỉ hiển thị (Read-only)
        public string? Phone { get; set; }
        public string? Province { get; set; }
    }
}