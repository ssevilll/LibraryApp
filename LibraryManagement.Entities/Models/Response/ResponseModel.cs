namespace LibraryManagement.DataAccess.Models.Response
{
    public class ResponseModel<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public T? Data { get; set; }
    }
}
