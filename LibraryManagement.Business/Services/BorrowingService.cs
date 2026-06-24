using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;

namespace LibraryManagement.Business.Services
{
    public class BorrowingService(
        IRepository<Borrowing> borrowingRepository,
        IRepository<Book> bookRepository,
        IRepository<AppUser> userRepository)
    //IBorrowingService
    {
        public async Task BorrowBookAsync(string userEmail, string bookTitle)
        {
            // Implement the logic to borrow a book for the user.
            // This might involve checking if the book is available, creating a borrowing record, etc.
            var user = await userRepository.GetByFilterAsync(u => u.Email == userEmail);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var book = await bookRepository.GetByFilterAsync(b => b.Title == bookTitle);
            if (book == null)
            {
                throw new Exception("Book not found.");
            }
            if (!book.InStock)
            {
                throw new Exception("Book is not available for borrowing.");
            }
            if (await borrowingRepository.IsExistAsync(b => b.BookId == book.Id && b.UserId == Guid.Parse(user.Id) && b.ReturnedDate == null))
            {
                throw new Exception("User has already borrowed this book and has not returned it yet.");
            }
            if (await borrowingRepository.IsExistAsync(b => b.BookId == book.Id && b.ReturnedDate == null))
            {
                throw new Exception("Book is currently borrowed by another user.");
            }
            if (user.Loan > 0)
            {
                throw new Exception("User has not paid their outstanding loans.");
            }
            await borrowingRepository.AddAsync(new Borrowing
            {
                UserId = Guid.Parse(user.Id),
                BookId = book.Id,
                BorrowedDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(5) // a 5-day borrowing period
            });
            book.InStock = false;
            await borrowingRepository.SaveChangesAsync();
            await bookRepository.SaveChangesAsync();

        }

        //returning a book
        public async Task ReturnBookAsync(string userEmail, string bookTitle)
        {
            var user = await userRepository.GetByFilterAsync(u => u.Email == userEmail);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var book = await bookRepository.GetByFilterAsync(b => b.Title == bookTitle);
            if (book == null)
            {
                throw new Exception("Book not found.");
            }
            var borrowing = await borrowingRepository.GetByFilterAsync(b => b.BookId == book.Id && b.UserId == Guid.Parse(user.Id) && b.ReturnedDate==null);
            if (borrowing == null)
            {
                throw new Exception("No borrowing record found for this user and book.");
            }
            borrowing.ReturnedDate = DateTime.UtcNow;
            if (borrowing.DueDate.HasValue && borrowing.ReturnedDate > borrowing.DueDate)
            {
                var daysLate = (borrowing.ReturnedDate.Value - borrowing.DueDate.Value).Days;
                user.Loan += daysLate * 1; // the fine is $1 per day
            }
            book.InStock = true;
            await bookRepository.SaveChangesAsync();
            await userRepository.SaveChangesAsync();
            await borrowingRepository.SaveChangesAsync();
        }
    }
}
