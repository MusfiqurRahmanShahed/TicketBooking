namespace TicketBookingSystem.ApiResponse
{
    public static class ApiResponseHelper
    {
        public static ApiResponse<T> Success<T>(T data, string message = "Request successful", int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode,
                Timestamp = DateTime.UtcNow,
                Errors = null
            };
        }

        public static ApiResponse<T> SuccessCreated<T>(T data, string message = "Resource created successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = StatusCodes.Status201Created,
                Timestamp = DateTime.UtcNow,
                Errors = null
            };
        }

        public static ApiResponse<T> Error<T>(string message, List<string> errors = null, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                StatusCode = statusCode,
                Timestamp = DateTime.UtcNow,
                Errors = errors ?? new List<string>()
            };
        }

        public static ApiResponse<T> NotFound<T>(string message = "Resource not found")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                StatusCode = StatusCodes.Status404NotFound,
                Timestamp = DateTime.UtcNow,
                Errors = new List<string> { message }
            };
        }
    }
}