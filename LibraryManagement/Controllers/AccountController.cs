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
        IRepository<Subscriber> subscriberRepository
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

            var user = await userManager.FindByEmailAsync(registerDto.Email);
            if (user != null)
            {
                return BadRequest(ResponseModelHelper.CreateConflictResponse<string>("User with this email already exists."));
            }

            //if (registerDto.IsSubscriber)
            //{
            //    await subscriberRepository.AddAsync(new Subscriber{ Email = registerDto.Email }); 
            //}

            var newUser = mapper.Map<AppUser>(registerDto);

            var result = await userManager.CreateAsync(newUser, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(errors));
            }

            await userManager.AddToRoleAsync(newUser, "Member");

            var token = await userManager.GenerateEmailConfirmationTokenAsync(newUser);
            var encodedToken = WebUtility.UrlEncode(token);
            var confirmationLink = $"https://localhost:5033/api/Account/confirmemail?email={newUser.Email}&token={encodedToken}";

            await emailService.SendEmailAsync(newUser.Email,
                                              "Confirm your email",
                                              $"Please confirm your email by clicking <a href='{confirmationLink}'>here</a>.");

            var responseData = new { Message = "User registered successfully. Please check your email to confirm your account." };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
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


        [HttpGet("confirmemail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));

            var decodedToken = WebUtility.UrlDecode(token);
            var result = await userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ResponseModelHelper.CreateErrorResponse<string>(errors));
            }

            var responseData = new { Message = "Email confirmed successfully" };
            return Ok(ResponseModelHelper.CreateSuccessResponse(responseData));
        }

        [HttpGet("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromQuery] string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>("User not found"));

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);
            //todo: change the link to the frontend reset password page
            var resetLink = $"https://localhost:5033/api/Account/resetpassword?email={user.Email}&token={encodedToken}";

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
