using Dapper;
using SolutionSV22T1020221.DataLayer.Interface;
using SolutionSV22T1020221.Model.Sales;
using System.Data;

namespace SolutionSV22T1020221.DataLayer.SQL
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString) { }

        // GIỮ NGUYÊN: Hàm thêm đơn hàng dùng Transaction (Rất tốt)
        public int Add(Order data, IEnumerable<OrderDetail> details)
        {
            using (var cn = GetConnection())
            {
                cn.Open();
                using (var transaction = cn.BeginTransaction())
                {
                    try
                    {
                        string sqlOrder = @"INSERT INTO Orders(CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, EmployeeID, Status)
                                            VALUES(@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, @EmployeeID, @Status);
                                            SELECT CAST(SCOPE_IDENTITY() as int);";

                        int orderId = cn.ExecuteScalar<int>(sqlOrder, new
                        {
                            data.CustomerID,
                            data.OrderTime,
                            data.DeliveryProvince,
                            data.DeliveryAddress,
                            data.EmployeeID,
                            data.Status
                        }, transaction);

                        string sqlDetail = @"INSERT INTO OrderDetails(OrderID, ProductID, Quantity, SalePrice)
                                             VALUES(@OrderID, @ProductID, @Quantity, @SalePrice)";

                        foreach (var item in details)
                        {
                            cn.Execute(sqlDetail, new
                            {
                                OrderID = orderId,
                                item.ProductID,
                                item.Quantity,
                                item.SalePrice
                            }, transaction);
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return 0;
                    }
                }
            }
        }

        // THAY THẾ: Hàm List dành cho Admin (Có JOIN để hiện Tên và Số điện thoại)
        public IList<Order> List(int page = 1, int pageSize = 10, int status = 0, string searchValue = "")
        {
            using (var cn = GetConnection())
            {
                // SQL này vừa JOIN lấy tên, vừa có phân trang (OFFSET/FETCH)
                string sql = @"SELECT o.*, 
                                      c.CustomerName, 
                                      c.Phone as CustomerPhone,
                                      e.FullName as EmployeeName
                               FROM Orders o
                               LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                               LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                               WHERE (@status = 0 OR o.Status = @status)
                                 AND (@searchValue = '' OR c.CustomerName LIKE @searchValue)
                               ORDER BY o.OrderTime DESC
                               OFFSET (@page - 1) * @pageSize ROWS
                               FETCH NEXT @pageSize ROWS ONLY";

                return cn.Query<Order>(sql, new
                {
                    page,
                    pageSize,
                    status,
                    searchValue = $"%{searchValue}%"
                }).ToList();
            }
        }

        // BỔ SUNG: Hàm đếm tổng số dòng (Để làm phân trang 1 2 3... ở giao diện)
        public int Count(int status = 0, string searchValue = "")
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT COUNT(*) 
                               FROM Orders o
                               LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                               WHERE (@status = 0 OR o.Status = @status)
                                 AND (@searchValue = '' OR c.CustomerName LIKE @searchValue)";
                return cn.ExecuteScalar<int>(sql, new { status, searchValue = $"%{searchValue}%" });
            }
        }

        // THAY THẾ: Hàm Get (JOIN để khi xem chi tiết hiện luôn tên nhân viên/khách)
        public Order? Get(int orderID)
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT o.*, c.CustomerName, c.Phone as CustomerPhone, e.FullName as EmployeeName
                               FROM Orders o
                               LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                               LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                               WHERE o.OrderID = @orderID";
                return cn.QueryFirstOrDefault<Order>(sql, new { orderID });
            }
        }

        // GIỮ NGUYÊN: Lấy danh sách sản phẩm trong đơn hàng
        public IList<OrderDetail> ListDetails(int orderID)
        {
            using (var cn = GetConnection())
            {
                return cn.Query<OrderDetail>("SELECT * FROM OrderDetails WHERE OrderID = @orderID", new { orderID }).ToList();
            }
        }

        // GIỮ NGUYÊN: Hàm dành cho trang Lịch sử của khách (Nếu cần)
        public IList<Order> ListByCustomer(int customerID)
        {
            using (var cn = GetConnection())
            {
                return cn.Query<Order>(@"SELECT * FROM Orders 
                                         WHERE CustomerID = @customerID 
                                         ORDER BY OrderTime DESC", new { customerID }).ToList();
            }
        }
    }
}