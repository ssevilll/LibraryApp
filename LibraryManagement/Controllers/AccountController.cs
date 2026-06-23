using AutoMapper;
using FluentValidation;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Models;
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
        EmailService emailService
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

    }
}
