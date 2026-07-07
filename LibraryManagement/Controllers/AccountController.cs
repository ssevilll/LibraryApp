using AutoMapper;
using FluentValidation;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using MailKit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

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
        IRepository<EmailVerification> emailVerificationRepository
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
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(errors));
            }

            await userManager.AddToRoleAsync(newUser, "Member");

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
            var validation = new LoginDtoValidator().Validate(loginDto);
            if (!validation.IsValid)
            {
                var error = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(error));
            }

            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user is null)
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>("Invalid username or password"));

            var passwordValid = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordValid)
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>("Invalid username or password"));

            if (!user.EmailConfirmed)
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>("Email is not confirmed. Please check your email."));

            var roles = await userManager.GetRolesAsync(user);
            var accessToken = jwtService.GenerateToken(user, roles, config);
            var refreshToken = jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await userManager.UpdateAsync(user);

            var responseData = new { RefreshToken = refreshToken, AccessToken = accessToken };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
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

            var latestCode = emailVerificationRepository
                .Query()
                .Where(v => v.UserId == user.Id)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefault();

            if (latestCode != null && latestCode.CreatedAt.AddSeconds(60) > DateTime.UtcNow)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Please wait 60 seconds before requesting another code."));
            }

            if (user == null)
                return BadRequest("User not found.");

            if (user.EmailConfirmed)
                return BadRequest("Email is already verified.");


            // Invalidate previous unused codes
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

            return Ok("A new verification code has been sent.");
        }


        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);
            //todo: change the link to the frontend reset password page
            var frontendUrl = config["Frontend:BaseUrl"];

            var resetLink =
                $"{frontendUrl}/Account/ResetPassword?email={Uri.EscapeDataString(user.Email!)}&token={encodedToken}";

            await emailService.SendEmailAsync(email,
                                              "Reset your password",
                                              $"You can reset your password by clicking <a href='{resetLink}'>here</a>.");

            var responseData = new { Message = "Password reset link has been sent to your email." };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
        }

        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            var user = await userManager.FindByEmailAsync(resetDto.Email);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));

            var result = await userManager.ResetPasswordAsync(user, resetDto.Token, resetDto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(errors));
            }

            var responseData = new { Message = "Password has been reset successfully." };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
        }

        //reserving a book
        //todo: authorize member role to reserve a book
        [HttpPost("reservebook")]
        public async Task<IActionResult> BorrowBook([FromBody] BookBorrowDto borrowBookDto)
        {
            var user = await userManager.FindByEmailAsync(borrowBookDto.UserEmail);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));
            try
            {
                await borrowingService.BorrowBookAsync(borrowBookDto.UserEmail, borrowBookDto.BookTitle);
            }
            catch (Exception ex)
            {
                //todo: log the exception
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(ex.Message));
            }
            var responseData = new { Message = "Book has been borrowed successfully." };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
        }

        //todo: authorize librarian role to return a book
        [HttpPost("returnbook")]
        public async Task<IActionResult> ReturnBook([FromBody] BookBorrowDto returnBookDto)
        {
            var user = await userManager.FindByEmailAsync(returnBookDto.UserEmail);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));
            try
            {
                await borrowingService.ReturnBookAsync(returnBookDto.UserEmail, returnBookDto.BookTitle);
            }
            catch (Exception ex)
            {
                //todo : log the exception
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(ex.Message));
            }
            var responseData = new { Message = "Book has been returned successfully." };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
        }
    }
}
