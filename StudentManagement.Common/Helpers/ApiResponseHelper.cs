using StudentManagement.Common.Models;

namespace StudentManagement.Common.Helpers
{
    public static class ApiResponseHelper
    {
        public static ApiResponse<T> Success<T>(
            T data,
            string message)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Failure<T>(
            string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default
            };
        }
    }
}