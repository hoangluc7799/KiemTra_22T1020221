using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Khởi tạo chức năng và lưu trữ thông tin các cấu hình sử dụng cho BusinessLayer
namespace SolutionSV22T1020221.BusinessLayer
{
    public static class Configuration
    {
        private static string _connectionString;

        //chuôi tham số kết nối đến csdl
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static string ConnectionString => _connectionString;
        //Thuộc tín cho phép lấy chuỗi tham số kết nối 
    }
}
