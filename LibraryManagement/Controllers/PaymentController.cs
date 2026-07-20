using LibraryManagement.Business.DTOs.PaymentDTOs;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class PaymentController(
        UserManager<AppUser> userManager,
        IRepository<Librarian> librarianRepository,
        IRepository<Payment> paymentRepository) : BaseController
    {

        [Authorize(Roles = "ADMIN")]
        [HttpGet("librarians")]
        public async Task<IActionResult> GetLibrarianPayments()
        {
            var payments = await paymentRepository.Query()
                .Include(p=> p.User)
                .Where(x => x.Type == PaymentType.SalaryPayment)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    LibrarianName = x.User.FullName,
                    Date = x.CreatedAt,
                    x.Amount,
                    Status = x.Status.ToString()
                })
                .ToListAsync();

            return Ok(payments);
        }

        [Authorize]
        [HttpGet("outstanding")]
        public async Task<IActionResult> GetOutstandingBalance()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            return Ok(new
            {
                user.Loan,
                user.Balance
            });
        }

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var payments = await paymentRepository.Query()
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.CreatedAt,
                    x.Amount,
                    Type = x.Type.ToString(),
                    Status = x.Status.ToString(),
                    x.Description,
                    x.TransactionId,
                    x.CardLast4Digits,
                })
                .ToListAsync();

            return Ok(payments);
        }

        [Authorize]
        [HttpPost("pay")]
        public async Task<IActionResult> PayLoan(PayLoanDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            if (dto.Amount > user.Loan)
                return BadRequest("Amount exceeds outstanding loan.");

            if (string.IsNullOrWhiteSpace(dto.CardNumber) || dto.CardNumber.Length < 12)
                return BadRequest("Invalid card number.");

            if (string.IsNullOrWhiteSpace(dto.Cvc))
                return BadRequest("Invalid CVC.");

            if (dto.ExpiryMonth < 1 || dto.ExpiryMonth > 12)
                return BadRequest("Invalid expiry month.");

            if (dto.ExpiryYear < DateTime.UtcNow.Year || dto.ExpiryYear > DateTime.UtcNow.Year + 20)
                return BadRequest("Invalid expiry year.");

            user.Loan -= dto.Amount;

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Amount = dto.Amount,
                CreatedAt = DateTime.UtcNow,
                Type = PaymentType.Loan,
                Status = PaymentStatus.Paid,
                Description = $"Visa ending {dto.CardNumber[^4..]}",
                CardLast4Digits = dto.CardNumber[^4..],
                TransactionId = Guid.NewGuid().ToString()
            };

            await paymentRepository.AddAsync(payment);

            await userManager.UpdateAsync(user);
            await paymentRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Payment successful.",
                RemainingLoan = user.Loan,
                PaymentId = payment.Id,
                payment.TransactionId
            });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPayment(Guid id)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var payment = await paymentRepository.Query()
                .Where(x => x.Id == id && x.UserId == user.Id)
                .Select(x => new
                {
                    x.Id,
                    x.CreatedAt,
                    x.Amount,
                    Type = x.Type.ToString(),
                    Status = x.Status.ToString(),
                    x.Description,
                    x.TransactionId,
                    x.CardLast4Digits
                })
                .FirstOrDefaultAsync();

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        [Authorize(Roles = "LIBRARIAN")]
        [HttpGet("mysalary")]
        public async Task<IActionResult> GetMySalary()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var librarian = await librarianRepository.Query()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (librarian == null)
                return NotFound("Librarian not found.");

            var history = await paymentRepository.Query()
                .Where(x =>
                    x.UserId == user.Id &&
                    x.Type == PaymentType.SalaryPayment)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    Date = x.CreatedAt,
                    Amount = x.Amount,
                    Method = $"Visa ****{x.CardLast4Digits}",
                    Status = x.Status.ToString()
                })
                .ToListAsync();

            var hasPendingPayout = await paymentRepository.Query()
                .AnyAsync(x =>
                    x.UserId == user.Id &&
                    x.Type == PaymentType.SalaryPayment &&
                    x.Status == PaymentStatus.Pending);

            return Ok(new
            {
                Librarian = new
                {
                    Name = librarian.User.FullName,
                    Salary = librarian.Salary,
                    SalaryStatus = hasPendingPayout
                        ? "PendingApproval"
                        : "Approved"
                },
                History = history
            });
        }

        [Authorize(Roles = "LIBRARIAN")]
        [HttpPost("checkoutsalary")]
        public async Task<IActionResult> CheckoutSalary([FromBody] CheckoutSalaryDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var librarian = await librarianRepository.Query()
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (librarian == null)
                return NotFound("Librarian not found.");


            var hasPendingRequest = await paymentRepository.Query()
                .AnyAsync(x =>
                    x.UserId == user.Id &&
                    x.Type == PaymentType.SalaryPayment &&
                    x.Status == PaymentStatus.Pending);

            if (hasPendingRequest)
                return BadRequest("You already have a pending payout request.");

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Amount = librarian.Salary,
                CreatedAt = DateTime.UtcNow,
                Type = PaymentType.SalaryPayment,
                Status = PaymentStatus.Pending,
                Description = "Salary payout request",
                CardLast4Digits = dto.Method.Length >= 4
                    ? dto.Method[^4..]
                    : null,
                TransactionId = Guid.NewGuid().ToString()
            };

            await paymentRepository.AddAsync(payment);

            librarian.SalaryStatus = SalaryStatus.PendingApproval;
            librarianRepository.Update(librarian);

            await paymentRepository.SaveChangesAsync();
            await librarianRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Salary payout request submitted successfully."
            });
        }
    }
}