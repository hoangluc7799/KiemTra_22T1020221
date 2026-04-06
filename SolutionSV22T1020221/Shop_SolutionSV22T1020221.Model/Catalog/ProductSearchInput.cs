namespace SolutionSV22T1020221.Model.Catalog
{
    public class ProductSearchInput
    {
        public string SearchValue { get; set; } = ""; // Từ khóa tìm kiếm
        public int CategoryID { get; set; } = 0;      // Lọc theo loại
        public decimal MinPrice { get; set; } = 0;    // Khoảng giá thấp nhất
        public decimal MaxPrice { get; set; } = 0;    // Khoảng giá cao nhất
        public int Page { get; set; } = 1;            // Trang hiện tại
        public int PageSize { get; set; } = 10;       // Số lượng SP mỗi trang
    }
}