using LibraryManagement.Business.DTOs.ChatDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Authorize]
    public class ChatController(
        UserManager<AppUser> userManager,
        IRepository<Conversation> conversationRepository,
        IRepository<Message> messageRepository
        ) : BaseController
    {
        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var conversations = await conversationRepository.Query()
                .Where(x => x.MemberId == user.Id || x.LibrarianId == user.Id)
                .Include(x => x.Member)
                .Include(x => x.Librarian)
                .Include(x => x.Messages)
                .ToListAsync();

            var result = conversations.Select(c =>
            {
                var last = c.Messages
                    .OrderByDescending(x => x.SentAt)
                    .FirstOrDefault();

                bool isMember = c.MemberId == user.Id;

                return new ConversationReturnDto
                {
                    ConversationId = c.Id,

                    OtherUserId = isMember
        ? c.LibrarianId
        : c.MemberId,

                    OtherUserName = isMember
        ? c.Librarian.FullName
        : c.Member.FullName,

                    LastMessage = last?.Text,

                    LastMessageTime = last?.SentAt,

                    UnreadCount = c.Messages.Count(x =>
                        !x.IsRead &&
                        x.SenderId != user.Id)
                };
            });

            return Ok(result);
        }


        [HttpPost("conversations")]
        public async Task<IActionResult> CreateConversation(CreateConversationDto dto)
        {
            var currentUser = await userManager.GetUserAsync(User);

            if (currentUser == null)
                return Unauthorized();

            var receiver = await userManager.FindByIdAsync(dto.ReceiverId);

            if (receiver == null)
                return NotFound("User not found.");

            // Can't chat with yourself
            if (currentUser.Id == receiver.Id)
                return BadRequest("You cannot start a conversation with yourself.");

            var currentUserRoles = await userManager.GetRolesAsync(currentUser);
            var receiverRoles = await userManager.GetRolesAsync(receiver);

            bool currentIsMember = currentUserRoles.Contains("MEMBER");
            bool currentIsLibrarian = currentUserRoles.Contains("LIBRARIAN");

            bool receiverIsMember = receiverRoles.Contains("MEMBER");
            bool receiverIsLibrarian = receiverRoles.Contains("LIBRARIAN");

            // Only MEMBER <-> LIBRARIAN conversations are allowed
            if ((currentIsMember && receiverIsMember) ||
                (currentIsLibrarian && receiverIsLibrarian))
            {
                return BadRequest("Only members and librarians can chat with each other.");
            }

            string memberId = currentIsMember ? currentUser.Id : receiver.Id;
            string librarianId = currentIsLibrarian ? currentUser.Id : receiver.Id;

            var existingConversation = await conversationRepository.GetByFilterAsync(
                x => x.MemberId == memberId &&
                     x.LibrarianId == librarianId);

            if (existingConversation != null)
            {
                return Ok(new
                {
                    ConversationId = existingConversation.Id
                });
            }

            var conversation = new Conversation
            {
                Id = Guid.NewGuid(),
                MemberId = memberId,
                LibrarianId = librarianId,
                CreatedAt = DateTime.UtcNow
            };

            await conversationRepository.AddAsync(conversation);
            await conversationRepository.SaveChangesAsync();

            return Ok(new
            {
                ConversationId = conversation.Id
            });
        }

        [HttpPost("messages")]
        public async Task<IActionResult> SendMessage(SendMessageDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var conversation = await conversationRepository.GetByFilterAsync(
                x => x.Id == dto.ConversationId &&
                     (x.MemberId == user.Id || x.LibrarianId == user.Id)
            );

            if (conversation == null)
                return NotFound("Conversation not found.");

            if (string.IsNullOrWhiteSpace(dto.Text))
                return BadRequest("Message cannot be empty.");

            var message = new Message
            {
                Id = Guid.NewGuid(),

                ConversationId = dto.ConversationId,

                SenderId = user.Id,

                Text = dto.Text.Trim(),

                SentAt = DateTime.UtcNow,

                IsRead = false
            };

            await messageRepository.AddAsync(message);

            await messageRepository.SaveChangesAsync();

            return Ok(new MessageReturnDto
            {
                Id = message.Id,

                ConversationId = message.ConversationId,

                SenderId = message.SenderId,

                Text = message.Text,

                SentAt = message.SentAt,

                IsRead = message.IsRead
            });
        }

        [HttpGet("conversations/{id}")]
        public async Task<IActionResult> GetMessages(Guid id)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var conversation = await conversationRepository.GetByFilterAsync(
                x => x.Id == id &&
                    (x.MemberId == user.Id || x.LibrarianId == user.Id));

            if (conversation == null)
                return NotFound();

            var messages = await messageRepository.Query()
                .Where(x => x.ConversationId == id)
                .OrderBy(x => x.SentAt)
                .ToListAsync();

            var result = messages.Select(x => new MessageReturnDto
            {
                Id = x.Id,

                ConversationId = x.ConversationId,

                SenderId = x.SenderId,

                Text = x.Text,

                SentAt = x.SentAt,

                IsRead = x.IsRead
            });

            return Ok(result);
        }

        [HttpPut("conversations/{id}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var messages = await messageRepository.Query()
                .Where(x => x.ConversationId == id &&
                            x.SenderId != user.Id &&
                            !x.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                messageRepository.Update(message);
            }

            await messageRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
