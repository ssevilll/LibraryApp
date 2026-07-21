using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using LibraryManagement.API.Controllers;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.DTOs.ProfileDTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Linq.Expressions;
using System.Security.Claims;

namespace LibraryManagement.Tests.Controllers;

public class AccountControllerTests
{
    private readonly Mock<IValidator<RegisterDto>>
        _registerValidatorMock;

    private readonly Mock<UserManager<AppUser>>
        _userManagerMock;

    private readonly Mock<RoleManager<IdentityRole>>
        _roleManagerMock;

    private readonly Mock<IMapper>
        _mapperMock;

    private readonly Mock<IConfiguration>
        _configurationMock;

    private readonly Mock<IEmailService>
        _emailServiceMock;

    private readonly Mock<IRepository<Subscriber>>
        _subscriberRepositoryMock;

    private readonly Mock<IRepository<EmailVerification>>
        _emailVerificationRepositoryMock;

    private readonly Mock<IRepository<Borrowing>>
        _borrowingRepositoryMock;

    private readonly Mock<IRepository<Librarian>>
        _librarianRepositoryMock;

    private readonly Mock<IRepository<Conversation>>
        _conversationRepositoryMock;

    private readonly Mock<IRepository<Message>>
        _messageRepositoryMock;

    private readonly Mock<JWTService>
        _jwtServiceMock;

    private readonly AccountController _controller;

    public AccountControllerTests()
    {
        _registerValidatorMock =
            new Mock<IValidator<RegisterDto>>();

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

        var roleStoreMock =
            new Mock<IRoleStore<IdentityRole>>();

        _roleManagerMock =
            new Mock<RoleManager<IdentityRole>>(
                roleStoreMock.Object,
                null!,
                null!,
                null!,
                null!);

        _mapperMock =
            new Mock<IMapper>();

        _configurationMock =
            new Mock<IConfiguration>();

        _emailServiceMock =
            new Mock<IEmailService>();

        _subscriberRepositoryMock =
            new Mock<IRepository<Subscriber>>();

        _emailVerificationRepositoryMock =
            new Mock<IRepository<EmailVerification>>();

        _borrowingRepositoryMock =
            new Mock<IRepository<Borrowing>>();

        _librarianRepositoryMock =
            new Mock<IRepository<Librarian>>();

        _conversationRepositoryMock =
            new Mock<IRepository<Conversation>>();

        _messageRepositoryMock =
            new Mock<IRepository<Message>>();

        _jwtServiceMock =
            new Mock<JWTService>();

        _jwtServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<AppUser>(),
                It.IsAny<IList<string>>(),
                It.IsAny<IConfiguration>()))
            .Returns("access-token");

        _jwtServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        _controller = new AccountController(
            _registerValidatorMock.Object,
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _mapperMock.Object,
            _configurationMock.Object,
            _jwtServiceMock.Object,
            _emailServiceMock.Object,
            null!, // BorrowingService
            _subscriberRepositoryMock.Object,
            _emailVerificationRepositoryMock.Object,
            _borrowingRepositoryMock.Object,
            _librarianRepositoryMock.Object,
            _conversationRepositoryMock.Object,
            _messageRepositoryMock.Object);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnOk_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            UserName = "user@test.com",
            FullName = "Test User",
            EmailConfirmed = true
        };

        var dto = new LoginDto
        {
            Email = "user@test.com",
            Password = "Password123!"
        };

        var roles = new List<string>
    {
        "MEMBER"
    };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(
                user,
                dto.Password))
            .ReturnsAsync(true);

        _librarianRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Librarian, bool>>>(),
                It.IsAny<Func<IQueryable<Librarian>, IQueryable<Librarian>>?>()))
            .ReturnsAsync((Librarian?)null);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(roles);

        _jwtServiceMock
            .Setup(x => x.GenerateToken(
                user,
                roles,
                It.IsAny<IConfiguration>()))
            .Returns("access-token");

        _jwtServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        _userManagerMock
            .Setup(x => x.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        var okResult =
            Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);

        Assert.Equal(
            "refresh-token",
            user.RefreshToken);

        Assert.True(
            user.RefreshTokenExpiry > DateTime.UtcNow);

        _userManagerMock.Verify(
            x => x.UpdateAsync(user),
            Times.Once);

        _jwtServiceMock.Verify(
            x => x.GenerateToken(
                user,
                roles,
                It.IsAny<IConfiguration>()),
            Times.Once);

        _jwtServiceMock.Verify(
            x => x.GenerateRefreshToken(),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnBadRequest_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "user@test.com",
            Password = "Password123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }


    [Fact]
    public async Task LoginAsync_ShouldReturnBadRequest_WhenPasswordIsInvalid()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = true
        };

        var dto = new LoginDto
        {
            Email = "user@test.com",
            Password = "WrongPassword123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(
                user,
                dto.Password))
            .ReturnsAsync(false);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnBadRequest_WhenEmailIsNotConfirmed()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = false
        };

        var dto = new LoginDto
        {
            Email = "user@test.com",
            Password = "Password123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(
                user,
                dto.Password))
            .ReturnsAsync(true);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task LoginAsync_ShouldRejectBlockedLibrarian()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "librarian@test.com",
            EmailConfirmed = true
        };

        var librarian = new Librarian
        {
            UserId = user.Id,
            IsBlocked = true,
            IsActive = true
        };

        var dto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(
                user,
                dto.Password))
            .ReturnsAsync(true);

        _librarianRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Librarian, bool>>>(),
                It.IsAny<Func<IQueryable<Librarian>, IQueryable<Librarian>>?>()))
            .ReturnsAsync(librarian);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task LoginAsync_ShouldRejectInactiveLibrarian()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "librarian@test.com",
            EmailConfirmed = true
        };

        var librarian = new Librarian
        {
            UserId = user.Id,
            IsBlocked = false,
            IsActive = false
        };

        var dto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(
                user,
                dto.Password))
            .ReturnsAsync(true);

        _librarianRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<Librarian, bool>>>(),
                It.IsAny<Func<IQueryable<Librarian>, IQueryable<Librarian>>?>()))
            .ReturnsAsync(librarian);

        // Act
        var result =
            await _controller.LoginAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnBadRequest_WhenValidationFails()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Email = "invalid-email"
        };

        var validationResult = new ValidationResult(
            new[]
            {
            new ValidationFailure(
                "Email",
                "Invalid email")
            });

        _registerValidatorMock
            .Setup(x => x.Validate(dto))
            .Returns(validationResult);

        // Act
        var result =
            await _controller.RegisterAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _userManagerMock.Verify(
            x => x.FindByEmailAsync(
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnBadRequest_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Email = "existing@test.com",
            Password = "Password123!"
        };

        _registerValidatorMock
            .Setup(x => x.Validate(dto))
            .Returns(new ValidationResult());

        var existingUser = new AppUser
        {
            Email = dto.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(existingUser);

        // Act
        var result =
            await _controller.RegisterAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _userManagerMock.Verify(
            x => x.CreateAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>()),
            Times.Never);
    }


    [Fact]
    public async Task RegisterAsync_ShouldReturnBadRequest_WhenUserCreationFails()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Email = "user@test.com",
            Password = "Password123!"
        };

        _registerValidatorMock
            .Setup(x => x.Validate(dto))
            .Returns(new ValidationResult());

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        var newUser = new AppUser
        {
            Email = dto.Email
        };

        _mapperMock
            .Setup(x => x.Map<AppUser>(dto))
            .Returns(newUser);

        var identityErrors = new[]
        {
        new IdentityError
        {
            Description = "Password is too weak"
        }
    };

        _userManagerMock
            .Setup(x => x.CreateAsync(
                newUser,
                dto.Password))
            .ReturnsAsync(
                IdentityResult.Failed(identityErrors));

        // Act
        var result =
            await _controller.RegisterAsync(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _userManagerMock.Verify(
            x => x.AddToRoleAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>()),
            Times.Never);
    }



    [Fact]
    public async Task RegisterAsync_ShouldRegisterUserSuccessfully()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Email = "user@test.com",
            Password = "Password123!",
            IsSubscriber = false
        };

        _registerValidatorMock
            .Setup(x => x.Validate(dto))
            .Returns(new ValidationResult());

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        var newUser = new AppUser
        {
            Id = "user-id",
            Email = dto.Email
        };

        _mapperMock
            .Setup(x => x.Map<AppUser>(dto))
            .Returns(newUser);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                newUser,
                dto.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                newUser,
                "MEMBER"))
            .ReturnsAsync(IdentityResult.Success);

        _emailVerificationRepositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<EmailVerification>()))
            .Returns(Task.CompletedTask);

        _emailVerificationRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _emailServiceMock
            .Setup(x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result =
            await _controller.RegisterAsync(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _userManagerMock.Verify(
            x => x.CreateAsync(
                newUser,
                dto.Password),
            Times.Once);

        _userManagerMock.Verify(
            x => x.AddToRoleAsync(
                newUser,
                "MEMBER"),
            Times.Once);

        _emailVerificationRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<EmailVerification>(
                    x => x.UserId == newUser.Id &&
                         x.Code.Length == 6 &&
                         !x.IsUsed)),
            Times.Once);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                newUser.Email!,
                "Email Verification",
                It.IsAny<string>()),
            Times.Once);
    }


    [Fact]
    public async Task RegisterAsync_ShouldCreateSubscriber_WhenIsSubscriberIsTrue()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Email = "subscriber@test.com",
            Password = "Password123!",
            IsSubscriber = true
        };

        _registerValidatorMock
            .Setup(x => x.Validate(dto))
            .Returns(new ValidationResult());

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        var newUser = new AppUser
        {
            Id = "user-id",
            Email = dto.Email
        };

        _mapperMock
            .Setup(x => x.Map<AppUser>(dto))
            .Returns(newUser);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                newUser,
                dto.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                newUser,
                "MEMBER"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        await _controller.RegisterAsync(dto);

        // Assert
        _subscriberRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<Subscriber>(
                    s => s.Email == dto.Email)),
            Times.Once);
    }


    [Fact]
    public async Task VerifyEmail_ShouldReturnBadRequest_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new VerifyEmailDto
        {
            Email = "unknown@test.com",
            Code = "123456"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result =
            await _controller.VerifyEmail(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _emailVerificationRepositoryMock.Verify(
            x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>(),
                It.IsAny<Func<IQueryable<EmailVerification>, IQueryable<EmailVerification>>?>()),
            Times.Never);
    }


    [Fact]
    public async Task VerifyEmail_ShouldReturnBadRequest_WhenVerificationCodeDoesNotExist()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var dto = new VerifyEmailDto
        {
            Email = user.Email,
            Code = "123456"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>(),
                It.IsAny<Func<IQueryable<EmailVerification>, IQueryable<EmailVerification>>?>()))
            .ReturnsAsync((EmailVerification?)null);

        // Act
        var result =
            await _controller.VerifyEmail(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }


    [Fact]
    public async Task VerifyEmail_ShouldReturnBadRequest_WhenCodeIsExpired()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var verification = new EmailVerification
        {
            UserId = user.Id,
            Code = "123456",
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1),
            IsUsed = false
        };

        var dto = new VerifyEmailDto
        {
            Email = user.Email,
            Code = "123456"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>(),
                It.IsAny<Func<IQueryable<EmailVerification>, IQueryable<EmailVerification>>?>()))
            .ReturnsAsync(verification);

        // Act
        var result =
            await _controller.VerifyEmail(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        Assert.False(user.EmailConfirmed);

        _emailVerificationRepositoryMock.Verify(
            x => x.Update(
                It.IsAny<EmailVerification>()),
            Times.Never);
    }


    [Fact]
    public async Task VerifyEmail_ShouldReturnBadRequest_WhenCodeIsInvalid()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var verification = new EmailVerification
        {
            UserId = user.Id,
            Code = "123456",
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            IsUsed = false
        };

        var dto = new VerifyEmailDto
        {
            Email = user.Email,
            Code = "999999"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>(),
                It.IsAny<Func<IQueryable<EmailVerification>, IQueryable<EmailVerification>>?>()))
            .ReturnsAsync(verification);

        // Act
        var result =
            await _controller.VerifyEmail(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        Assert.False(user.EmailConfirmed);

        _emailVerificationRepositoryMock.Verify(
            x => x.Update(
                It.IsAny<EmailVerification>()),
            Times.Never);
    }


    [Fact]
    public async Task VerifyEmail_ShouldVerifyUserSuccessfully()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = false
        };

        var verification = new EmailVerification
        {
            UserId = user.Id,
            Code = "123456",
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            IsUsed = false
        };

        var dto = new VerifyEmailDto
        {
            Email = user.Email,
            Code = "123456"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.GetByFilterAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>(),
                It.IsAny<Func<IQueryable<EmailVerification>, IQueryable<EmailVerification>>?>()))
            .ReturnsAsync(verification);

        _emailVerificationRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _userManagerMock
            .Setup(x => x.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result =
            await _controller.VerifyEmail(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        Assert.True(verification.IsUsed);
        Assert.True(user.EmailConfirmed);

        _emailVerificationRepositoryMock.Verify(
            x => x.Update(verification),
            Times.Once);

        _emailVerificationRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        _userManagerMock.Verify(
            x => x.UpdateAsync(user),
            Times.Once);
    }


    [Fact]
    public async Task ResendVerificationCode_ShouldReturnBadRequest_WhenEmailIsAlreadyVerified()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = true
        };

        var dto = new ResendVerificationDto
        {
            Email = user.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        // Act
        var result =
            await _controller.ResendVerificationCode(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _emailVerificationRepositoryMock.Verify(
            x => x.Query(),
            Times.Never);
    }



    [Fact]
    public async Task ResendVerificationCode_ShouldReturnBadRequest_When60SecondsHaveNotPassed()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = false
        };

        var dto = new ResendVerificationDto
        {
            Email = user.Email
        };

        var latestCode = new EmailVerification
        {
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow.AddSeconds(-30),
            Code = "123456",
            IsUsed = false
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.Query())
            .Returns(new List<EmailVerification>
            {
            latestCode
            }.AsQueryable());

        // Act
        var result =
            await _controller.ResendVerificationCode(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _emailVerificationRepositoryMock.Verify(
            x => x.GetAllAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>()),
            Times.Never);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }


    [Fact]
    public async Task ResendVerificationCode_ShouldCreateAndSendNewCodeSuccessfully()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com",
            EmailConfirmed = false
        };

        var oldCode = new EmailVerification
        {
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow.AddMinutes(-5),
            Code = "111111",
            IsUsed = false
        };

        var dto = new ResendVerificationDto
        {
            Email = user.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _emailVerificationRepositoryMock
            .Setup(x => x.Query())
            .Returns(new List<EmailVerification>
            {
            oldCode
            }.AsQueryable());

        _emailVerificationRepositoryMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<Expression<Func<EmailVerification, bool>>>()))
            .ReturnsAsync(new List<EmailVerification>
            {
            oldCode
            });

        _emailVerificationRepositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<EmailVerification>()))
            .Returns(Task.CompletedTask);

        _emailVerificationRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _emailServiceMock
            .Setup(x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result =
            await _controller.ResendVerificationCode(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        Assert.True(oldCode.IsUsed);

        _emailVerificationRepositoryMock.Verify(
            x => x.Update(oldCode),
            Times.Once);

        _emailVerificationRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<EmailVerification>(
                    x =>
                        x.UserId == user.Id &&
                        x.Code.Length == 6 &&
                        !x.IsUsed)),
            Times.Once);

        _emailVerificationRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Email Verification",
                It.Is<string>(
                    body => body.Contains("verification code"))),
            Times.Once);
    }


    [Fact]
    public async Task ForgotPassword_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new ForgotPasswordDto
        {
            Email = "unknown@test.com"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result =
            await _controller.ForgotPassword(dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);

        _userManagerMock.Verify(
            x => x.GeneratePasswordResetTokenAsync(
                It.IsAny<AppUser>()),
            Times.Never);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }


    [Fact]
    public async Task ForgotPassword_ShouldSendResetEmailSuccessfully()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var dto = new ForgotPasswordDto
        {
            Email = user.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.GeneratePasswordResetTokenAsync(user))
            .ReturnsAsync("reset-token");

        _configurationMock
            .Setup(x => x["Frontend:BaseUrl"])
            .Returns("http://localhost:5136");

        _emailServiceMock
            .Setup(x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result =
            await _controller.ForgotPassword(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _userManagerMock.Verify(
            x => x.GeneratePasswordResetTokenAsync(user),
            Times.Once);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                user.Email!,
                "Reset your password",
                It.Is<string>(
                    body =>
                        body.Contains("http://localhost:5136") &&
                        body.Contains("reset-token"))),
            Times.Once);
    }


    [Fact]
    public async Task ResetPassword_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new ResetPasswordDto
        {
            Email = "unknown@test.com",
            Token = "token",
            NewPassword = "NewPassword123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result =
            await _controller.ResetPassword(dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);

        _userManagerMock.Verify(
            x => x.ResetPasswordAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }


    [Fact]
    public async Task ResetPassword_ShouldReturnBadRequest_WhenResetFails()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var dto = new ResetPasswordDto
        {
            Email = user.Email,
            Token = "invalid-token",
            NewPassword = "weak"
        };

        var errors = new[]
        {
        new IdentityError
        {
            Description = "Invalid reset token"
        }
    };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword))
            .ReturnsAsync(
                IdentityResult.Failed(errors));

        // Act
        var result =
            await _controller.ResetPassword(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }


    [Fact]
    public async Task ResetPassword_ShouldReturnOk_WhenResetSucceeds()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        var dto = new ResetPasswordDto
        {
            Email = user.Email,
            Token = "valid-token",
            NewPassword = "NewPassword123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result =
            await _controller.ResetPassword(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _userManagerMock.Verify(
            x => x.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword),
            Times.Once);
    }






    private void SetAuthenticatedUser(string userId)
    {
        var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            userId)
    };

        var identity = new ClaimsIdentity(
            claims,
            "TestAuthentication");

        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = principal
                }
            };
    }

    [Fact]
    public async Task GetProfile_ShouldReturnUnauthorized_WhenUserIdClaimIsMissing()
    {
        // Arrange
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity())
                }
            };

        // Act
        var result =
            await _controller.GetProfile();

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }


    [Fact]
    public async Task GetProfile_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        SetAuthenticatedUser("user-id");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-id"))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result =
            await _controller.GetProfile();

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }


    [Fact]
    public async Task GetProfile_ShouldReturnUserProfile_WhenUserExists()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            FullName = "Test User",
            Email = "user@test.com",
            IsSubscribed = true
        };

        SetAuthenticatedUser(user.Id);

        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);

        // Act
        var result =
            await _controller.GetProfile();

        // Assert
        var okResult =
            Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);
    }


    [Fact]
    public async Task UpdateProfile_ShouldReturnUnauthorized_WhenUserIdClaimIsMissing()
    {
        // Arrange
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity())
                }
            };

        var dto = new UpdateProfileDto
        {
            FullName = "New Name"
        };

        // Act
        var result =
            await _controller.UpdateProfile(dto);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }


    [Fact]
    public async Task UpdateProfile_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        SetAuthenticatedUser("user-id");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-id"))
            .ReturnsAsync((AppUser?)null);

        var dto = new UpdateProfileDto
        {
            FullName = "New Name"
        };

        // Act
        var result =
            await _controller.UpdateProfile(dto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }


    [Fact]
    public async Task UpdateProfile_ShouldUpdateFullNameSuccessfully()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            FullName = "Old Name",
            Email = "user@test.com"
        };

        SetAuthenticatedUser(user.Id);

        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        var dto = new UpdateProfileDto
        {
            FullName = "New Name"
        };

        // Act
        var result =
            await _controller.UpdateProfile(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        Assert.Equal(
            "New Name",
            user.FullName);

        _userManagerMock.Verify(
            x => x.UpdateAsync(user),
            Times.Once);
    }



    [Fact]
    public async Task ChangePassword_ShouldReturnUnauthorized_WhenUserIdClaimIsMissing()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPassword123!",
            NewPassword = "NewPassword123!"
        };

        // Act
        var result = await _controller.ChangePassword(dto);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task ChangePassword_ShouldReturnUnauthorized_WhenUserDoesNotExist()
    {
        // Arrange
        SetAuthenticatedUser("user-id");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-id"))
            .ReturnsAsync((AppUser?)null);

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPassword123!",
            NewPassword = "NewPassword123!"
        };

        // Act
        var result = await _controller.ChangePassword(dto);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }


    [Fact]
    public async Task ChangePassword_ShouldReturnBadRequest_WhenPasswordChangeFails()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetAuthenticatedUser(user.Id);

        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);

        var errors = new[]
        {
        new IdentityError
        {
            Description = "Incorrect password."
        }
    };

        _userManagerMock
            .Setup(x => x.ChangePasswordAsync(
                user,
                "OldPassword123!",
                "NewPassword123!"))
            .ReturnsAsync(IdentityResult.Failed(errors));

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPassword123!",
            NewPassword = "NewPassword123!"
        };

        // Act
        var result = await _controller.ChangePassword(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _userManagerMock.Verify(
            x => x.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword),
            Times.Once);
    }


    [Fact]
    public async Task ChangePassword_ShouldReturnOk_WhenPasswordChangesSuccessfully()
    {
        // Arrange
        var user = new AppUser
        {
            Id = "user-id",
            Email = "user@test.com"
        };

        SetAuthenticatedUser(user.Id);

        _userManagerMock
            .Setup(x => x.FindByIdAsync(user.Id))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.ChangePasswordAsync(
                user,
                "OldPassword123!",
                "NewPassword123!"))
            .ReturnsAsync(IdentityResult.Success);

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPassword123!",
            NewPassword = "NewPassword123!"
        };

        // Act
        var result = await _controller.ChangePassword(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _userManagerMock.Verify(
            x => x.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword),
            Times.Once);
    }

    

}

