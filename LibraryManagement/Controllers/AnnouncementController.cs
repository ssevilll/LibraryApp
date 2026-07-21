using AutoMapper;
using LibraryManagement.Business.DTOs.AnnouncementDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class AnnouncementController(
        IRepository<Announcement> announcementRepository,
        IMapper mapper,
        IConfiguration config,
        EmailService emailService,
        IRepository<Subscriber> subscriberRepository
    ) : BaseController
    {
        [HttpGet]
        public IActionResult GetAllAnnouncements()
        {
            var query = announcementRepository
                .Query()
                .OrderByDescending(a => a.AnnounceDate);

            var announcements = query.ToList();
            var dto = mapper.Map<List<AnnouncementReturnDto>>(announcements);

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateAnnouncement([FromBody] AnnouncementCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(errors));
            }

            var announcement = mapper.Map<Announcement>(createDto);
            announcement.AnnounceDate = DateTime.UtcNow;

            await announcementRepository.AddAsync(announcement);
            await announcementRepository.SaveChangesAsync();

            if (announcement.IsImportant)
            {
                var subscribers = await subscriberRepository.GetAllAsync();

                var frontendUrl = config["Frontend:BaseUrl"];
                var link = $"{frontendUrl}/announcements";

                foreach (var subscriber in subscribers)
                {
                    await emailService.SendEmailAsync(
                        subscriber.Email!,
                        "Important Announcement",
                        $@"
                        <h2>Library Management</h2>
                        <p>Dear subscriber,</p>
                        <p>A new announcement has been made:</p>
                        <h3>{announcement.Title}</h3>
                        <p>Click <a href='{link}'>here</a> to view the announcement.</p>");
                }
            }

            var dto = mapper.Map<AnnouncementReturnDto>(announcement);

            return CreatedAtAction(
                nameof(GetAllAnnouncements),
                new { id = announcement.Id },
                ResponseModelHelper.CreateSuccessResponse(dto));
        }
        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(Guid id)
        {
            var announcement = await announcementRepository.GetByIdAsync(id);

            if (announcement == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "Announcement not found."));
            }

            announcementRepository.Delete(id);
            await announcementRepository.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Announcement deleted successfully."
            }));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnnouncement(Guid id, [FromBody] AnnouncementUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(errors));
            }

            var announcement = await announcementRepository.GetByIdAsync(id);

            if (announcement == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "Announcement not found."));
            }

            mapper.Map(updateDto, announcement);

            announcementRepository.Update(announcement);
            await announcementRepository.SaveChangesAsync();

            var dto = mapper.Map<AnnouncementReturnDto>(announcement);

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }
    }
}