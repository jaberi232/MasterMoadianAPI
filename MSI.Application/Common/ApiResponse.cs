namespace MSI.Application.Common
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; }

        public T Data { get; set; }

        public List<string> Errors { get; set; }

        public DateTime ResponseTime { get; set; } = DateTime.Now;

        public static ApiResponse<T> Success(T data, string message = "Operation completed successfully.")
        {
            return new ApiResponse<T> { IsSuccess = true, StatusCode = 200, Data = data, Message = message };
        }

        public static ApiResponse<T> Failure(int statusCode, string message, List<string> errors = null)
        {
            return new ApiResponse<T> { IsSuccess = false, StatusCode = statusCode, Message = message, Errors = errors };
        }
    }

}
