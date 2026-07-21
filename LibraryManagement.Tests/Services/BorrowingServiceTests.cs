using System.Linq.Expressions;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace LibraryManagement.Tests.Services;

public class BorrowingServiceTests
{
    private readonly Mock<IRepository<Borrowing>> _borrowingRepositoryMock;
    private readonly Mock<IRepository<Book>> _bookRepositoryMock;
    private readonly Mock<IRepository<AppUser>> _userRepositoryMock;
    private readonly Mock<UserManager<AppUser>> _userManagerMock;

    private readonly BorrowingService _service;

    public BorrowingServiceTests()
    {
        _borrowingRepositoryMock = new Mock<IRepository<Borrowing>>();
        _bookRepositoryMock = new Mock<IRepository<Book>>();
        _userRepositoryMock = new Mock<IRepository<AppUser>>();

        var userStoreMock = new Mock<IUserStore<AppUser>>();

        _userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!
        );

        _service = new BorrowingService(
            _borrowingRepositoryMock.Object,
            _bookRepositoryMock.Object,
            _userRepositoryMock.Object,
            _userManagerMock.Object
        );
    }

    private void SetupUser(AppUser user)
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);
    }

    private void SetupBook(Book book)
    {
        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(book.Id))
            .ReturnsAsync(book);
    }

    private void SetupAllBorrowingChecksAsFalse()
    {
        _borrowingRepositoryMock
            .Setup(x => x.IsExistAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>()))
            .ReturnsAsync(false);
    }

    // =========================================================
    // BORROW BOOK TESTS
    // =========================================================

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = "user-id";
        var bookId = Guid.NewGuid();

        _userManagerMock
            .Setup(x => x.FindByIdAsync(userId))
            .ReturnsAsync((AppUser?)null);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(userId, bookId));

        // Assert
        Assert.Equal("User not found.", exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenBookDoesNotExist()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var bookId = Guid.NewGuid();

        SetupUser(user);

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(bookId))
            .ReturnsAsync((Book?)null);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, bookId));

        // Assert
        Assert.Equal("Book not found.", exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenBookIsNotInStock()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = false
        };

        SetupUser(user);
        SetupBook(book);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "Book is not available for borrowing.",
            exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenUserAlreadyBorrowedSameBook()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = true
        };

        SetupUser(user);
        SetupBook(book);

        _borrowingRepositoryMock
            .Setup(x => x.IsExistAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>()))
            .ReturnsAsync(true);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "User has already borrowed this book and has not returned it yet.",
            exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenBookIsBorrowedByAnotherUser()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = true
        };

        SetupUser(user);
        SetupBook(book);

        var callNumber = 0;

        _borrowingRepositoryMock
            .Setup(x => x.IsExistAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>()))
            .ReturnsAsync(() =>
            {
                callNumber++;

                // First check:
                // Same user + same book
                if (callNumber == 1)
                    return false;

                // Second check:
                // Any user + same book
                if (callNumber == 2)
                    return true;

                return false;
            });

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "Book is currently borrowed by another user.",
            exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenUserHasOutstandingLoan()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 10
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = true
        };

        SetupUser(user);
        SetupBook(book);
        SetupAllBorrowingChecksAsFalse();

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "User has not paid their outstanding loans.",
            exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldThrow_WhenUserHasAnotherActiveBorrowing()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = true
        };

        SetupUser(user);
        SetupBook(book);

        var callNumber = 0;

        _borrowingRepositoryMock
            .Setup(x => x.IsExistAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>()))
            .ReturnsAsync(() =>
            {
                callNumber++;

                // First check: same book + same user
                if (callNumber == 1)
                    return false;

                // Second check: same book borrowed by anyone
                if (callNumber == 2)
                    return false;

                // Third check: user has another active borrowing
                if (callNumber == 3)
                    return true;

                return false;
            });

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.BorrowBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "User already has an active borrowing.",
            exception.Message);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldCreatePendingBorrowing_WhenEverythingIsValid()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = true
        };

        SetupUser(user);
        SetupBook(book);
        SetupAllBorrowingChecksAsFalse();

        Borrowing? createdBorrowing = null;

        _borrowingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Borrowing>()))
            .Callback<Borrowing>(borrowing =>
            {
                createdBorrowing = borrowing;
            })
            .Returns(Task.CompletedTask);

        // Act
        await _service.BorrowBookAsync(user.Id, book.Id);

        // Assert
        Assert.NotNull(createdBorrowing);

        Assert.Equal(user.Id, createdBorrowing.UserId);
        Assert.Equal(book.Id, createdBorrowing.BookId);
        Assert.Equal(
            BorrowStatus.Pending,
            createdBorrowing.BookStatus);

        _borrowingRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Borrowing>()),
            Times.Once);

        _borrowingRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    // =========================================================
    // RETURN BOOK TESTS
    // =========================================================

    [Fact]
    public async Task ReturnBookAsync_ShouldThrow_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = "user-id";
        var bookId = Guid.NewGuid();

        _userManagerMock
            .Setup(x => x.FindByIdAsync(userId))
            .ReturnsAsync((AppUser?)null);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.ReturnBookAsync(userId, bookId));

        // Assert
        Assert.Equal("User not found.", exception.Message);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldThrow_WhenBookDoesNotExist()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id"
        };

        var bookId = Guid.NewGuid();

        SetupUser(user);

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(bookId))
            .ReturnsAsync((Book?)null);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.ReturnBookAsync(user.Id, bookId));

        // Assert
        Assert.Equal("Book not found.", exception.Message);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldThrow_WhenBorrowingDoesNotExist()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id"
        };

        var book = new Book
        {
            Id = Guid.NewGuid()
        };

        SetupUser(user);
        SetupBook(book);

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync((Borrowing?)null);

        // Act
        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.ReturnBookAsync(user.Id, book.Id));

        // Assert
        Assert.Equal(
            "No borrowing record found for this user and book.",
            exception.Message);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldMarkBookAsInStock()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = false
        };

        var borrowing = new Borrowing
        {
            BookId = book.Id,
            UserId = user.Id,
            ReturnedDate = null
        };

        SetupUser(user);
        SetupBook(book);

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync(borrowing);

        // Act
        await _service.ReturnBookAsync(user.Id, book.Id);

        // Assert
        Assert.True(book.InStock);
        Assert.NotNull(borrowing.ReturnedDate);

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        _borrowingRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldAddFine_WhenBookIsReturnedLate()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = false
        };

        var borrowing = new Borrowing
        {
            BookId = book.Id,
            UserId = user.Id,
            DueDate = DateTime.UtcNow.AddDays(-5),
            ReturnedDate = null
        };

        SetupUser(user);
        SetupBook(book);

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync(borrowing);

        // Act
        await _service.ReturnBookAsync(user.Id, book.Id);

        // Assert
        Assert.True(user.Loan >= 4);
        Assert.NotNull(borrowing.ReturnedDate);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldNotAddFine_WhenBookIsReturnedOnTime()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Loan = 0
        };

        var book = new Book
        {
            Id = Guid.NewGuid(),
            InStock = false
        };

        var borrowing = new Borrowing
        {
            BookId = book.Id,
            UserId = user.Id,
            DueDate = DateTime.UtcNow.AddDays(5),
            ReturnedDate = null
        };

        SetupUser(user);
        SetupBook(book);

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync(borrowing);

        // Act
        await _service.ReturnBookAsync(user.Id, book.Id);

        // Assert
        Assert.Equal(0, user.Loan);
        Assert.NotNull(borrowing.ReturnedDate);
    }
}