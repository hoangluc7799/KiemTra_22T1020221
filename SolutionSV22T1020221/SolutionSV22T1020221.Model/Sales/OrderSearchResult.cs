using System.Collections.Generic;

namespace SolutionSV22T1020221.Models.Sales
{
    /// <summary>
    /// Model này dùng để truyền dữ liệu sang View "OrderSearchResult.cshtml"
    /// </summary>
    public class OrderSearchResult
    {
        public int Page { get; set; }
        public int PageCount { get; set; }
        public int RowCount { get; set; }
        public string SearchValue { get; set; } = "";

        // Sử dụng danh sách các OrderSearchInfo (đã có CustomerPhone, EmployeeName...)
        public List<OrderSearchInfo> DataItems { get; set; } = new List<OrderSearchInfo>();
    }
}