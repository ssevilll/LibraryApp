namespace LibraryManagement.Business.Interfaces
{
    public interface IBorrowingService
    {
        Task BorrowBookAsync(string userId, Guid id);
        Task ReturnBookAsync(string userId, Guid bookId);
    }
}
