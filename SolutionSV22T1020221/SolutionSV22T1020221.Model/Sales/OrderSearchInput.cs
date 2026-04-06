using System;
using SolutionSV22T1020221.Models.Common;

namespace SolutionSV22T1020221.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng (Dùng int để nhận giá trị từ Dropdown dễ hơn)
        /// </summary>
        public int Status { get; set; } = 0;

        /// <summary>
        /// Từ ngày
        /// </summary>
        public DateTime? FromTime { get; set; }

        /// <summary>
        /// Đến ngày
        /// </summary>
        public DateTime? ToTime { get; set; }
    }
}