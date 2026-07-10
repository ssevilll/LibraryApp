namespace LibraryManagement.Presentation.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public int StatusCode { get; set; }

        public object? Errors { get; set; }

        public T? Data { get; set; }
    }
}
