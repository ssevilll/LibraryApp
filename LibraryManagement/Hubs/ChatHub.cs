using LibraryManagement.Business.DTOs.ChatDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace LibraryManagement.API.Hubs;

[Authorize]
public class ChatHub(
    IRepository<Message> messageRepository,
    IRepository<Conversation> conversationRepository,
    UserManager<AppUser> userManager)
    : Hub
{
    public override async Task OnConnectedAsync()
    {
        var user = await userManager.GetUserAsync(Context.User);

        if (user != null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, user.Id);
        }

        await base.OnConnectedAsync();
    }

    public async Task SendMessage(SendMessageDto dto)
    {
        var sender = await userManager.GetUserAsync(Context.User);

        if (sender == null)
            return;

        var conversation = await conversationRepository.GetByIdAsync(dto.ConversationId);

        if (conversation == null ||
            (conversation.MemberId != sender.Id &&
             conversation.LibrarianId != sender.Id))
        {
            return;
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = dto.ConversationId,
            SenderId = sender.Id,
            Text = dto.Text,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await messageRepository.AddAsync(message);
        await messageRepository.SaveChangesAsync();

        var messageDto = new MessageReturnDto
        {
            Id = message.Id,
            SenderId = sender.Id,
            Text = message.Text,
            SentAt = message.SentAt,
            IsRead = false,
            ConversationId = message.ConversationId
        };

        // Send to member
        await Clients.Group(conversation.MemberId)
            .SendAsync("ReceiveMessage", messageDto);

        // Send to librarian
        await Clients.Group(conversation.LibrarianId)
            .SendAsync("ReceiveMessage", messageDto);
    }

}