namespace SolutionSV22T1020221.Model.Account
{
    public class UserAccount
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Province { get; set; }
        public string? Address { get; set; } // Nên thêm dòng này để khớp với DB
    }
}