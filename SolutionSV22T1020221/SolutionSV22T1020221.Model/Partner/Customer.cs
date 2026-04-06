using System.ComponentModel.DataAnnotations;

namespace SolutionSV22T1020221.Models.Partner
{
    /// <summary>
    /// Thông tin Khách hàng
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Tên người liên hệ/Tên giao dịch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;

        /// <summary>
        /// Tỉnh/thành
        /// </summary>
        public string? Province { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Trạng thái khóa tài khoản
        /// Đổi thành bool (không null) để tránh lỗi Tag Helper Checkbox
        /// </summary>
        public bool IsLocked { get; set; } = false;
    }
}