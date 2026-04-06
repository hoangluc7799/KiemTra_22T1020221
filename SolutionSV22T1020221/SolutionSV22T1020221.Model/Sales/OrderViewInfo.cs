namespace SolutionSV22T1020221.Models.Sales
{
    public class OrderViewInfo : Order
    {
        public new string CustomerName { get; set; } = string.Empty;
        public new string EmployeeName { get; set; } = string.Empty;
        public new string StatusDescription { get; set; } = string.Empty;
        
        // Thêm trường này để fix lỗi "@item.CustomerPhone" ở View
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerProvince { get; set; } = "";
    }
}