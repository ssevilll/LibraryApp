using AutoMapper;
using LibraryManagement.API.Controllers;
using LibraryManagement.Business.DTOs.BorrowingDTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Linq.Expressions;

namespace LibraryManagement.Tests.Controllers;

public class BorrowingControllerTests
{
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IRepository<Borrowing>> _borrowingRepositoryMock;
    private readonly Mock<IRepository<Book>> _bookRepositoryMock;
    private readonly Mock<IRepository<AppUser>> _userRepositoryMock;
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly Mock<IEmailService> _emailServiceMock;

    private readonly BorrowingController _controller;

    public BorrowingControllerTests()
    {
        _mapperMock = new Mock<IMapper>();

        _borrowingRepositoryMock =
            new Mock<IRepository<Borrowing>>();

        _bookRepositoryMock =
            new Mock<IRepository<Book>>();

        _userRepositoryMock =
            new Mock<IRepository<AppUser>>();

        var userStoreMock =
            new Mock<IUserStore<AppUser>>();

        _userManagerMock =
            new Mock<UserManager<AppUser>>(
                userStoreMock.Object,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!);

        _emailServiceMock =
            new Mock<IEmailService>();

        _controller = new BorrowingController(
            _mapperMock.Object,
            _borrowingRepositoryMock.Object,
            _bookRepositoryMock.Object,
            _userRepositoryMock.Object,
            _userManagerMock.Object,
            _emailServiceMock.Object);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldReturnBadRequest_WhenDtoIsNull()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        // Act
        var result = await _controller.UpdateBorrowing(
            borrowingId,
            null!);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldReturnNotFound_WhenBorrowingDoesNotExist()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync((Borrowing?)null);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Approved
        };

        // Act
        var result = await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book"
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book
        };

        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync(borrowing);

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-id"))
            .ReturnsAsync((AppUser?)null);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Approved
        };

        // Act
        var result = await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldApproveBorrowing()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            InStock = true
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book,
            BookStatus = BorrowStatus.Pending
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Approved
        };

        BorrowingReturnDto mappedDto = new();

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(mappedDto);

        // Act
        var result = await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Approved,
            borrowing.BookStatus);

        Assert.False(book.InStock);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Book Borrowing Approved",
                It.IsAny<string>()),
            Times.Once);

        _borrowingRepositoryMock.Verify(
            x => x.Update(borrowing),
            Times.Once);

        _borrowingRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldMarkBorrowingAsBorrowed()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            InStock = true
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Borrowed
        };

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(new BorrowingReturnDto());

        // Act
        await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Borrowed,
            borrowing.BookStatus);

        Assert.NotNull(borrowing.BorrowedDate);
        Assert.NotNull(borrowing.DueDate);

        Assert.False(book.InStock);

        var daysUntilDue =
            (borrowing.DueDate.Value - borrowing.BorrowedDate.Value).Days;

        Assert.Equal(5, daysUntilDue);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Book Borrowing Confirmation",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldCalculateFine_WhenBorrowingIsOverdue()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            InStock = false
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book,
            DueDate = DateTime.UtcNow.AddDays(-5)
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            Loan = 0
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Overdue
        };

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(new BorrowingReturnDto());

        // Act
        await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Overdue,
            borrowing.BookStatus);

        Assert.True(borrowing.Fine >= 4);
        Assert.Equal(borrowing.Fine, user.Loan);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Book Borrowing Overdue",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldReturnBookAndCalculateFine()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            InStock = false
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book,
            DueDate = DateTime.UtcNow.AddDays(-3)
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            Loan = 0
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Returned
        };

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(new BorrowingReturnDto());

        // Act
        await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Returned,
            borrowing.BookStatus);

        Assert.NotNull(borrowing.ReturnedDate);
        Assert.True(borrowing.Fine >= 2);

        Assert.Equal(borrowing.Fine, user.Loan);

        Assert.True(book.InStock);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Book Returned Confirmation",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldCancelBorrowing()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            InStock = false
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Cancelled
        };

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(new BorrowingReturnDto());

        // Act
        await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Cancelled,
            borrowing.BookStatus);

        Assert.True(book.InStock);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Book Borrowing Cancelled",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateBorrowing_ShouldSetStatusToPending()
    {
        // Arrange
        var borrowingId = Guid.NewGuid();

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book"
        };

        var borrowing = new Borrowing
        {
            Id = borrowingId,
            BookId = book.Id,
            UserId = "user-id",
            Book = book
        };

        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetupBorrowing(borrowing);
        SetupUser(user);

        var dto = new BorrowingUpdateDto
        {
            BookStatus = BorrowStatus.Pending
        };

        _mapperMock
            .Setup(x => x.Map<BorrowingReturnDto>(
                It.IsAny<Borrowing>()))
            .Returns(new BorrowingReturnDto());

        // Act
        await _controller.UpdateBorrowing(
            borrowingId,
            dto);

        // Assert
        Assert.Equal(
            BorrowStatus.Pending,
            borrowing.BookStatus);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    private void SetupBorrowing(Borrowing borrowing)
    {
        _borrowingRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Borrowing, bool>>>(),
                It.IsAny<Func<IQueryable<Borrowing>, IQueryable<Borrowing>>?>()))
            .ReturnsAsync(borrowing);
    }

    private void SetupUser(AppUser user)
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);
    }
}