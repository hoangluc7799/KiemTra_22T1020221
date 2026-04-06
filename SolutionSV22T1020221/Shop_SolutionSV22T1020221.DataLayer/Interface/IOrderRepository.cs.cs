using SolutionSV22T1020221.Model.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolutionSV22T1020221.DataLayer.Interface
{
    public interface IOrderRepository
    {
        /// <summary>
        /// Lưu đơn hàng mới và danh sách chi tiết món hàng (Dùng Transaction)
        /// </summary>
        int Add(Order data, IEnumerable<OrderDetail> details);

        /// <summary>
        /// Lấy danh sách lịch sử đơn hàng của một khách hàng cụ thể
        /// </summary>
        IList<Order> ListByCustomer(int customerID);

        /// <summary>
        /// Xem thông tin chung của 1 đơn hàng
        /// </summary>
        Order? Get(int orderID);

        /// <summary>
        /// Xem danh sách các sản phẩm đã mua trong 1 đơn hàng
        /// </summary>
        IList<OrderDetail> ListDetails(int orderID);
    }
}
