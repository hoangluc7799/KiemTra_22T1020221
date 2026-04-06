public class ApiResult
{
    public ApiResult() { } // Constructor mặc định

    public ApiResult(int code, string message) // Thêm cái này
    {
        Code = code;
        Message = message;
    }

    public int Code { get; set; }
    public string Message { get; set; } = "";
}