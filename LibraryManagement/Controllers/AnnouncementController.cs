using AutoMapper;
using LibraryManagement.Business.DTOs.AnnouncementDTOs;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace LibraryManagement.API.Controllers
{
    public class AnnouncementController(
        IRepository<Announcement> announcementRepository,
        IMapper mapper,
        EmailService emailService,
        IRepository<Subscriber> subscriberRepository
        ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            var announcements = await announcementRepository.GetAllAsync();
            var dto = mapper.Map<List<AnnouncementReturnDto>>(announcements);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnnouncement([FromBody] AnnouncementCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var announcement = mapper.Map<Announcement>(createDto);
            announcement.AnnounceDate = DateTime.UtcNow;
            await announcementRepository.AddAsync(announcement);
            await announcementRepository.SaveChangesAsync();
            if (announcement.IsImportant)
            {
                var subscribers = await subscriberRepository.GetAllAsync();
                foreach (var subscriber in subscribers)
                {
                    await emailService.SendEmailAsync(
                        subscriber.Email!,
                        "Email Verification",
                        $@"
                        <h2>Library Management</h2>
                        <p>Dear subscriber,</p>
                        <p>A new announcement has been made:</p>
                        <h1>{announcement.Title}</h1>
                        <p>{announcement.Content}</p>
                        <p>This announcement was made on <strong>{announcement.AnnounceDate}</strong>.</p>");
                }
            }
            var dto = mapper.Map<AnnouncementReturnDto>(announcement);
            return CreatedAtAction(nameof(GetAllAnnouncements), new { id = announcement.Id }, dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(Guid id)
        {
            var announcement = await announcementRepository.GetByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }
            announcementRepository.Delete(id);
            await announcementRepository.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAnnouncement(Guid id, [FromBody] AnnouncementUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var announcement = await announcementRepository.GetByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }
            mapper.Map(updateDto, announcement);
            announcementRepository.Update(announcement);
            await announcementRepository.SaveChangesAsync();
            return NoContent();
        }
    }
}
