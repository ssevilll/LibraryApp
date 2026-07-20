using AutoMapper;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class LibrarianController(
        IRepository<Librarian> librarianRepository,
        IRepository<Payment> paymentRepository,
        UserManager<AppUser> userManager,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetLibrarians()
        {
            var librarians = await librarianRepository.GetAllAsync(query =>
                query.Include(x => x.User)
                     .Include(x => x.Library));

            var dtos = mapper.Map<List<LibrarianReturnDto>>(librarians);

            foreach (var dto in dtos)
            {
                var librarian = librarians.First(x => x.Id == dto.Id);

                dto.HasPendingPayout = await paymentRepository.Query()
                    .AnyAsync(p =>
                        p.UserId == librarian.UserId &&
                        p.Type == PaymentType.SalaryPayment &&
                        p.Status == PaymentStatus.Pending);
            }

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibrarianById(Guid id)
        {
            var librarian = await librarianRepository.GetByFilterAsync(
                x => x.Id == id,
                query => query.Include(x => x.User)
                              .Include(x => x.Library));

            if (librarian == null)
                return NotFound();

            return Ok(mapper.Map<LibrarianReturnDto>(librarian));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateLibrarian([FromBody] LibrarianCreateDto dto)
        {
            if (await userManager.FindByEmailAsync(dto.Email) != null)
            {
                return BadRequest("A user with this email already exists.");
            }

            var user = new AppUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(x => x.Description));
            }

            await userManager.AddToRoleAsync(user, "LIBRARIAN");

            var librarian = new Librarian
            {
                UserId = user.Id,
                Salary = dto.Salary,
                SalaryStatus = SalaryStatus.PendingApproval,
                LibraryId = dto.LibraryId,
                IsActive = true,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            };

            await librarianRepository.AddAsync(librarian);
            await librarianRepository.SaveChangesAsync();

            librarian = await librarianRepository.GetByFilterAsync(
                x => x.Id == librarian.Id,
                query => query.Include(x => x.User)
                              .Include(x => x.Library));

            return CreatedAtAction(
                nameof(GetLibrarianById),
                new { id = librarian!.Id },
                mapper.Map<LibrarianReturnDto>(librarian));
        }


        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLibrarian(Guid id, [FromBody] LibrarianUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(errors);
            }

            if (dto == null)
                return BadRequest("Invalid data.");

            var librarian = await librarianRepository.GetByFilterAsync(
                x => x.Id == id,
                query => query.Include(x => x.User));

            if (librarian == null)
                return NotFound();

            librarian.Salary = dto.Salary;
            librarian.LibraryId = dto.LibraryId;

            // Status
            librarian.IsActive = dto.IsActive;
            librarian.IsBlocked = dto.IsBlocked;

            // User information
            librarian.User.FullName = dto.FullName;
            librarian.User.Email = dto.Email;
            librarian.User.UserName = dto.Email;

            var result = await userManager.UpdateAsync(librarian.User);

            if (!result.Succeeded)
            {
                return BadRequest(
                    result.Errors.Select(x => x.Description)
                );
            }

            librarianRepository.Update(librarian);

            await librarianRepository.SaveChangesAsync();

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(
                    "Librarian updated successfully."
                )
            );
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}/approve-payout")]
        public async Task<IActionResult> ApprovePayout(Guid id)
        {
            var librarian = await librarianRepository.GetByFilterAsync(
                x => x.Id == id,
                q => q.Include(x => x.User));

            if (librarian == null)
                return NotFound();

            var payment = await paymentRepository.Query()
                .Where(x =>
                    x.UserId == librarian.UserId &&
                    x.Type == PaymentType.SalaryPayment &&
                    x.Status == PaymentStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (payment == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        "No pending payout request found."));
            }

            payment.Status = PaymentStatus.Paid;

            librarian.SalaryStatus = SalaryStatus.Approved;

            librarianRepository.Update(librarian);
            paymentRepository.Update(payment);

            await paymentRepository.SaveChangesAsync();
            await librarianRepository.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse("Payout approved."));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibrarian(Guid id)
        {
            var librarian = await librarianRepository.GetByFilterAsync(
                x => x.Id == id,
                query => query.Include(x => x.User));

            if (librarian == null)
                return NotFound();

            librarianRepository.Delete(id);
            await librarianRepository.SaveChangesAsync();

            await userManager.DeleteAsync(librarian.User);

            return Ok("Librarian deleted successfully.");
        }
    }
}