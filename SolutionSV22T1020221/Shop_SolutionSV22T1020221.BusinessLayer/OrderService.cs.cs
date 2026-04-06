using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.DataLayer.SQL;
using SolutionSV22T1020221.Model.Sales;

namespace SolutionSV22T1020221.BusinessLayer
{
    public static class OrderService
    {
        private static IOrderRepository _orderDB;

        public static void Initialize(string connectionString)
        {
            _orderDB = new OrderRepository(connectionString);
        }

        public static int PlaceOrder(Order data, IEnumerable<OrderDetail> details)
        {
            // Có thể thêm logic kiểm tra giỏ hàng trống ở đây
            return _orderDB.Add(data, details);
        }

        public static List<Order> GetHistory(int customerID)
        {
            return _orderDB.ListByCustomer(customerID).ToList();
        }

        public static Order? GetOrder(int orderID)
        {
            return _orderDB.Get(orderID);
        }

        public static List<OrderDetail> GetOrderDetails(int orderID)
        {
            return _orderDB.ListDetails(orderID).ToList();
        }
    }
}