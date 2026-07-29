namespace IMS.Helpers
{
    public sealed class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T? data, string message = "Success") => new()
        {
            Success = true,
            Message = message, 
            Data = data
        };
    }
}
