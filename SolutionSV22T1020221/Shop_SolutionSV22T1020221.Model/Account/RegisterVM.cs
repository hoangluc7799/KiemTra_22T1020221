namespace SolutionSV22T1020221.Model.Account
{
    public class RegisterVM
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = ""; // Để so khớp lúc đăng ký
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public string? Province { get; set; }
    }
}