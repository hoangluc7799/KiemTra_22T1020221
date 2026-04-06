using System;

namespace SolutionSV22T1020221.Model.Sales
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime OrderTime { get; set; }

        // Sửa các trường này để khớp với CSDL bài thi
        public string DeliveryProvince { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public int EmployeeID { get; set; }

        // Các trường thời gian có thể NULL trong DB (cho phép nợ/chưa cập nhật)
        public DateTime? AcceptTime { get; set; }
        public int? ShipperID { get; set; }
        public DateTime? ShippedTime { get; set; }
        public DateTime? FinishedTime { get; set; }

        public int Status { get; set; }
    }
}