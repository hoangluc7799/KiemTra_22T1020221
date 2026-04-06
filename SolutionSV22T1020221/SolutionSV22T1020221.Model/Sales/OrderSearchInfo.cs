namespace SolutionSV22T1020221.Models.Sales
{
    public class OrderSearchInfo : Order
    {
        // Thêm từ khóa 'new' để báo hiệu bạn cố tình ghi đè thuộc tính của lớp cha
        public new string CustomerName { get; set; } = "";
        public new string EmployeeName { get; set; } = "";

        public string CustomerPhone { get; set; } = "";
        public decimal SumOfPrice { get; set; }
    }
}