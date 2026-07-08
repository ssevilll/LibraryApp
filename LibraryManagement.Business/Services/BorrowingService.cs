using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagement.Business.Services
{
    public class BorrowingService(
        IRepository<Borrowing> borrowingRepository,
        IRepository<Book> bookRepository,
        IRepository<AppUser> userRepository,
        UserManager<AppUser> userManager)
    //IBorrowingService
    {
        public async Task BorrowBookAsync(string userId, Guid id)
        {
            // Implement the logic to borrow a book for the user.
            // This might involve checking if the book is available, creating a borrowing record, etc.
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var book = await bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                throw new Exception("Book not found.");
            }
            if (!book.InStock)
            {
                throw new Exception("Book is not available for borrowing.");
            }
            if (await borrowingRepository.IsExistAsync(b => b.BookId == book.Id && b.UserId ==user.Id && b.ReturnedDate == null))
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
            if (await borrowingRepository.IsExistAsync(b => b.UserId == user.Id && b.ReturnedDate == null))
            {
                throw new Exception("User has already borrowed a book and has not returned it yet.");
            }
            await borrowingRepository.AddAsync(new Borrowing
            {
                UserId = user.Id,
                BookId = book.Id,
                BorrowedDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(7), // a 7-day borrowing period
                BookStatus = BorrowStatus.Pending
            });
            book.InStock = false;
            await borrowingRepository.SaveChangesAsync();
            await bookRepository.SaveChangesAsync();
        }

        //returning a book
        public async Task ReturnBookAsync(string userId, Guid bookId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                throw new Exception("Book not found.");
            }
            var borrowing = await borrowingRepository.GetByFilterAsync(b => b.BookId == book.Id && b.UserId == user.Id && b.ReturnedDate==null);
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
