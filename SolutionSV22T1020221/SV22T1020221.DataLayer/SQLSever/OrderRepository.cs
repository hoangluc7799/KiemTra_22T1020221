using Dapper;
using Microsoft.Data.SqlClient;
using SolutionSV22T1020221.DataLayer.SQLServer;
using SolutionSV22T1020221.DataLayers.Interfaces;
using SolutionSV22T1020221.Models.Common;
using SolutionSV22T1020221.Models.Sales;

namespace SolutionSV22T1020221.DataLayers.SQLServer
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString) { }

        // ==========================================
        // 1. QUẢN LÝ THÔNG TIN CHÍNH CỦA ĐƠN HÀNG
        // ==========================================

        public async Task<int> AddAsync(Order data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Khi thêm mới, thường các cột AcceptTime, ShippedTime, FinishedTime, EmployeeID, ShipperID sẽ để null
                // Status thường được gán giá trị mặc định là 1 (Đơn hàng mới tạo)
                var sql = @"INSERT INTO Orders(
                                CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, 
                                EmployeeID, AcceptTime, ShipperID, ShippedTime, FinishedTime, Status)
                            VALUES(
                                @CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, 
                                @EmployeeID, @AcceptTime, @ShipperID, @ShippedTime, @FinishedTime, @Status);
                            SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Cập nhật toàn bộ thông tin đơn hàng theo quá trình xử lý (Duyệt, Giao, Hoàn tất...)
                var sql = @"UPDATE Orders 
                            SET CustomerID = @CustomerID,
                                OrderTime = @OrderTime,
                                DeliveryProvince = @DeliveryProvince,
                                DeliveryAddress = @DeliveryAddress,
                                EmployeeID = @EmployeeID,
                                AcceptTime = @AcceptTime,
                                ShipperID = @ShipperID,
                                ShippedTime = @ShippedTime,
                                FinishedTime = @FinishedTime,
                                Status = @Status
                            WHERE OrderID = @OrderID";
                return await connection.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> DeleteAsync(int orderID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Xóa chi tiết đơn hàng trước khi xóa đơn hàng để không bị lỗi khóa ngoại (Foreign Key)
                var sql = @"DELETE FROM OrderDetails WHERE OrderID = @OrderID;
                            DELETE FROM Orders WHERE OrderID = @OrderID;";
                return await connection.ExecuteAsync(sql, new { OrderID = orderID }) > 0;
            }
        }

        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT o.*, 
                           c.CustomerName, c.ContactName as CustomerContactName, 
                           c.Email as CustomerEmail, c.Address as CustomerAddress, 
                           c.Phone as CustomerPhone,
                           c.Province as CustomerProvince, -- THÊM DÒNG NÀY ĐỂ LẤY TỈNH THÀNH CỦA KHÁCH
                           e.FullName as EmployeeName,
                           s.ShipperName, 
                           s.Phone as ShipperPhone,
                           CASE o.Status
                                WHEN 1 THEN N'Đơn hàng mới'
                                WHEN 2 THEN N'Đã duyệt'
                                WHEN 3 THEN N'Đang giao hàng'
                                WHEN 4 THEN N'Hoàn tất'
                                WHEN -1 THEN N'Bị hủy'
                                WHEN -2 THEN N'Bị từ chối'
                                ELSE N''
                           END as StatusDescription
                    FROM Orders o
                    LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                    LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                    LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                    WHERE o.OrderID = @OrderID";
                return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { OrderID = orderID });
            }
        }

        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Tìm kiếm theo Trạng thái (Status) và Tên khách hàng (SearchValue)
                var sql = @"SELECT o.*, 
                                   c.CustomerName, c.ContactName as CustomerContactName, c.Address as CustomerAddress, c.Email as CustomerEmail,
                                   e.FullName as EmployeeName,
                                   s.ShipperName, s.Phone as ShipperPhone
                            FROM Orders o
                            LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                            LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                            LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                            WHERE (@Status = 0 OR o.Status = @Status)
                              AND (@SearchValue = '' OR c.CustomerName LIKE @SearchValue)
                            ORDER BY o.OrderTime DESC
                            OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

                            SELECT COUNT(*) 
                            FROM Orders o
                            LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                            WHERE (@Status = 0 OR o.Status = @Status)
                              AND (@SearchValue = '' OR c.CustomerName LIKE @SearchValue);";

                using (var multi = await connection.QueryMultipleAsync(sql, new
                {
                    Status = input.Status,
                    SearchValue = $"%{input.SearchValue}%",
                    Page = input.Page,
                    PageSize = input.PageSize
                }))
                {
                    return new PagedResult<OrderViewInfo>
                    {
                        DataItems = (await multi.ReadAsync<OrderViewInfo>()).ToList(),
                        RowCount = await multi.ReadFirstAsync<int>(),
                        PageSize = input.PageSize,
                        Page = input.Page
                    };
                }
            }
        }

        // ==========================================
        // 2. QUẢN LÝ CHI TIẾT ĐƠN HÀNG (ORDER DETAILS)
        // ==========================================

        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"INSERT INTO OrderDetails(OrderID, ProductID, Quantity, SalePrice)
                            VALUES(@OrderID, @ProductID, @Quantity, @SalePrice)";
                return await connection.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"UPDATE OrderDetails 
                            SET Quantity = @Quantity, 
                                SalePrice = @SalePrice 
                            WHERE OrderID = @OrderID AND ProductID = @ProductID";
                return await connection.ExecuteAsync(sql, data) > 0;
            }
        }

        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM OrderDetails WHERE OrderID = @OrderID AND ProductID = @ProductID";
                return await connection.ExecuteAsync(sql, new { OrderID = orderID, ProductID = productID }) > 0;
            }
        }

        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Lấy chi tiết đơn hàng kèm thông tin sản phẩm (Tên, Ảnh, Đơn vị tính)
                var sql = @"SELECT od.*, p.ProductName, p.Photo, p.Unit
                            FROM OrderDetails od
                            JOIN Products p ON od.ProductID = p.ProductID
                            WHERE od.OrderID = @OrderID AND od.ProductID = @ProductID";
                return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql, new { OrderID = orderID, ProductID = productID });
            }
        }

        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT od.*, 
                           p.ProductName, 
                           p.Unit
                    FROM OrderDetails od
                    JOIN Products p ON od.ProductID = p.ProductID
                    WHERE od.OrderID = @OrderID";
                return (await connection.QueryAsync<OrderDetailViewInfo>(sql, new { OrderID = orderID })).ToList();
            }
        }
    }
}