namespace LibraryProject.API.Common
{
    /// <summary>
    /// Standard API envelope for responses without data payload.
    /// </summary>
    public class ApiResponse
    {
        public bool   Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Ok(string message = "Success") =>
            new() { Success = true, Message = message };

        public static ApiResponse Fail(string message) =>
            new() { Success = false, Message = message };
    }

    /// <summary>
    /// Standard API envelope for responses with a data payload.
    /// </summary>
    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success") =>
            new() { Success = true, Message = message, Data = data };

        public new static ApiResponse<T> Fail(string message) =>
            new() { Success = false, Message = message };
    }
}

