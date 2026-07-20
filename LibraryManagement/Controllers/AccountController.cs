using AutoMapper;
using FluentValidation;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.ProfileDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using LibraryManagement.DataAccess.Enums;
using MailKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;


namespace LibraryManagement.API.Controllers
{
    public class AccountController(
        IValidator<RegisterDto> registerValidator,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IMapper mapper,
        IConfiguration config,
        JWTService jwtService,
        EmailService emailService,
        BorrowingService borrowingService,
        IRepository<Subscriber> subscriberRepository,
        IRepository<EmailVerification> emailVerificationRepository,
        IRepository<Borrowing> borrowingRepository,
        IRepository<Librarian> librarianRepository,
        IRepository<Conversation> conversationRepository,
        IRepository<Message> messageRepository
        ) : BaseController
    {

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
        {
            var validation = registerValidator.Validate(registerDto);
            if (!validation.IsValid)
            {
                var error = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(error));
            }

            var existingUser = await userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return BadRequest(ResponseModelHelper.CreateConflictResponse<string>(
                    "User with this email already exists."));
            }

            if (registerDto.IsSubscriber)
            {
                await subscriberRepository.AddAsync(new Subscriber
                {
                    Email = registerDto.Email
                });
            }

            var newUser = mapper.Map<AppUser>(registerDto);

            var result = await userManager.CreateAsync(newUser, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => e.Description)
                    .ToList();

                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(errors));
            }

            await userManager.AddToRoleAsync(newUser, "MEMBER");

            // Generate a 6-digit code
            var random = new Random();
            var code = random.Next(100000, 1000000).ToString();

            // Save verification
            await emailVerificationRepository.AddAsync(new EmailVerification
            {
                UserId = newUser.Id,
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            });
            await emailVerificationRepository.SaveChangesAsync();

            // Send email
            await emailService.SendEmailAsync(
                newUser.Email!,
                "Email Verification",
                $@"
                <h2>Library Management</h2>
                <p>Thank you for registering.</p>
                <p>Your verification code is:</p>
                <h1>{code}</h1>
                <p>This code expires in <strong>10 minutes</strong>.</p>
                <p>If you didn't create this account, you can ignore this email.</p>");

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Registration successful. Please enter the verification code sent to your email."
            }));
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            var validation = new LoginDtoValidator()
                .Validate(loginDto);

            if (!validation.IsValid)
            {
                var error = validation.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ResponseModelHelper
                        .CreateBadRequestResponse<object>(error)
                );
            }

            var user = await userManager
                .FindByEmailAsync(loginDto.Email);

            if (user is null)
            {
                return BadRequest(
                    ResponseModelHelper
                        .CreateBadRequestResponse<object>(
                            "Invalid username or password"
                        )
                );
            }

            var passwordValid = await userManager
                .CheckPasswordAsync(
                    user,
                    loginDto.Password
                );

            if (!passwordValid)
            {
                return BadRequest(
                    ResponseModelHelper
                        .CreateBadRequestResponse<object>(
                            "Invalid username or password"
                        )
                );
            }

            if (!user.EmailConfirmed)
            {
                return BadRequest(
                    ResponseModelHelper
                        .CreateBadRequestResponse<object>(
                            "Email is not confirmed. Please check your email."
                        )
                );
            }

            // Check librarian status
            var librarian = await librarianRepository
                .GetByFilterAsync(
                    x => x.UserId == user.Id
                );

            if (librarian != null)
            {
                if (librarian.IsBlocked)
                {
                    return BadRequest(
                        ResponseModelHelper
                            .CreateBadRequestResponse<object>(
                                "Your librarian account has been blocked."
                            )
                    );
                }

                if (!librarian.IsActive)
                {
                    return BadRequest(
                        ResponseModelHelper
                            .CreateBadRequestResponse<object>(
                                "Your librarian account is inactive."
                            )
                    );
                }
            }

            var roles = await userManager
                .GetRolesAsync(user);

            var accessToken = jwtService
                .GenerateToken(
                    user,
                    roles,
                    config
                );

            var refreshToken = jwtService
                .GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(7);

            await userManager.UpdateAsync(user);

            var responseData = new
            {
                RefreshToken = refreshToken,
                AccessToken = accessToken,
                Role = roles.FirstOrDefault()
            };

            return Ok(
                ResponseModelHelper
                    .CreateSuccessResponse(responseData)
            );
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>("Invalid email."));
            }

            var verification = await emailVerificationRepository.GetByFilterAsync(v =>
                v.UserId == user.Id &&
                !v.IsUsed);

            if (verification == null)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>("Verification code not found."));
            }

            if (verification.ExpiresAt < DateTime.UtcNow)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>("Verification code has expired."));
            }

            if (verification.Code != dto.Code)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>("Invalid verification code."));
            }

            verification.IsUsed = true;
            emailVerificationRepository.Update(verification);
            await emailVerificationRepository.SaveChangesAsync();

            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Email verified successfully."
            }));
        }

        [HttpPost("resend-verification-code")]
        public async Task<IActionResult> ResendVerificationCode([FromBody] ResendVerificationDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "User not found."));
            }

            if (user.EmailConfirmed)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Email is already verified."));
            }

            var latestCode = emailVerificationRepository
                .Query()
                .Where(v => v.UserId == user.Id)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefault();

            if (latestCode != null &&
                latestCode.CreatedAt.AddSeconds(60) > DateTime.UtcNow)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Please wait 60 seconds before requesting another code."));
            }

            var oldCodes = await emailVerificationRepository.GetAllAsync(v =>
                v.UserId == user.Id && !v.IsUsed);

            foreach (var code in oldCodes)
            {
                code.IsUsed = true;
                emailVerificationRepository.Update(code);
            }

            var newCode = Random.Shared.Next(100000, 1000000).ToString();

            await emailVerificationRepository.AddAsync(new EmailVerification
            {
                UserId = user.Id,
                Code = newCode,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            });

            await emailVerificationRepository.SaveChangesAsync();

            await emailService.SendEmailAsync(
                user.Email!,
                "Email Verification",
                $"Your new verification code is <b>{newCode}</b>.");

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "A new verification code has been sent."
            }));
        }

        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "User not found"));
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);

            var frontendUrl = config["Frontend:BaseUrl"];

            var resetLink =
                $"{frontendUrl}/Account/ResetPassword?email={Uri.EscapeDataString(user.Email!)}&token={encodedToken}";

            await emailService.SendEmailAsync(
                user.Email!,
                "Reset your password",
                $"You can reset your password by clicking <a href='{resetLink}'>here</a>.");

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Password reset link has been sent to your email."
            }));
        }

        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            var user = await userManager.FindByEmailAsync(resetDto.Email);

            if (user == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "User not found"));
            }

            var result = await userManager.ResetPasswordAsync(
                user,
                resetDto.Token,
                resetDto.NewPassword);


            if (!result.Succeeded)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        result.Errors.Select(e => e.Description).ToList()));
            }

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(new
                {
                    Message = "Password has been reset successfully."
                }));
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var user = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                return NotFound();

            var result = new
            {
                user.FullName,
                user.Email,
                user.IsSubscribed
            };

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var user = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                return NotFound();

            user.FullName = dto.FullName;

            await userManager.UpdateAsync(user);

            return Ok(ResponseModelHelper.CreateSuccessResponse("Profile updated successfully."));
        }

        [Authorize]
        [HttpPut("changePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var user = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                return Unauthorized();

            var result = await userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    result.Errors.Select(e => e.Description).ToList()));
            }

            return Ok(ResponseModelHelper.CreateSuccessResponse("Password changed successfully."));
        }

        [Authorize]
        [HttpGet("my-current")]
        public async Task<IActionResult> GetMyCurrentBooks()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();


            var borrowings = await borrowingRepository.Query()
                .Where(x => x.UserId == userId &&
                            x.BookStatus != BorrowStatus.Returned &&
                            x.BookStatus != BorrowStatus.Cancelled)
                .Include(x => x.Book)
                .ThenInclude(x => x.Author)
                .ToListAsync();



            var result = borrowings.Select(x => new MyBorrowedBookDto
            {
                Id = x.Id,
                BookId = x.BookId,
                Title = x.Book.Title,
                Author = x.Book.Author.Name,
                Image = x.Book.MainImageUrl,
                BorrowedDate = x.BorrowedDate,
                DueDate = x.DueDate,
                Status = x.CurrentStatus.ToString(),
                Fine = x.Fine
            });

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize]
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            var borrowings = await borrowingRepository.Query()
                .Where(x => x.UserId == userId && x.BookStatus == BorrowStatus.Returned)
                .Include(x => x.Book)
                .ThenInclude(b => b.Author)
                .ToListAsync();

            var result = borrowings.Select(x => new BorrowHistoryDto
            {
                Id = x.Id,
                BookId = x.BookId,
                Title = x.Book.Title,
                Author = x.Book.Author.Name,
                Image = x.Book.MainImageUrl,
                BorrowedDate = new DateTime(x.BorrowedDate.Value.Year, x.BorrowedDate.Value.Month, x.BorrowedDate.Value.Day),
                ReturnedDate = new DateTime(x.ReturnedDate.Value.Year, x.ReturnedDate.Value.Month, x.ReturnedDate.Value.Day)
            });

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccount()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            if (await borrowingRepository.Query()
                .AnyAsync(x =>
                    x.UserId == user.Id &&
                    x.BookStatus == BorrowStatus.Borrowed))
            {
                return BadRequest(
                    "Return all borrowed books before deleting your account."
                );
            }

            if (user.Loan > 0)
            {
                return BadRequest(
                    "Outstanding balance must be paid before deleting your account."
                );
            }

            // 1. Find conversations where the user is either member or librarian
            var conversations = await conversationRepository
                .Query()
                .Where(x =>
                    x.MemberId == user.Id ||
                    x.LibrarianId == user.Id)
                .ToListAsync();

            var conversationIds = conversations
                .Select(x => x.Id)
                .ToList();

            // 2. Delete messages belonging to those conversations
            if (conversationIds.Any())
            {
                var messages = await messageRepository
                    .Query()
                    .Where(x => conversationIds.Contains(x.ConversationId))
                    .ToListAsync();

                messageRepository.RemoveRange(messages);

                await messageRepository.SaveChangesAsync();
            }

            // 3. Delete the conversations
            conversationRepository.RemoveRange(conversations);

            await conversationRepository.SaveChangesAsync();

            // 4. Finally delete the Identity user
            var result = await userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(new
            {
                Message = "Account deleted successfully."
            });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            if (User.IsInRole("LIBRARIAN"))
            {
                var librarian = await librarianRepository.GetByFilterAsync(x => x.UserId == user.Id);
                return Ok(new
                {
                    id = user.Id,
                    name = user.FullName,
                    email = user.Email,
                    role = "Librarian",
                    libraryId = librarian.LibraryId
                });
            }
            else
            {
                return Ok(new
                {
                    id = user.Id,
                    name = user.FullName,
                    email = user.Email,
                    role = "Member"
                });
            }
        }
    }
}
