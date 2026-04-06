namespace SolutionSV22T1020221.Model.Sales
{
    public class OrderStatus
    {
        public int StatusID { get; set; }
        public string StatusName { get; set; } = ""; // Mới, Đang giao, Thành công...
        public string Description { get; set; } = "";
    }
}