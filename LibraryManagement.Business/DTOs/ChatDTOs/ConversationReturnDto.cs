namespace LibraryManagement.Business.DTOs.ChatDTOs
{
    public class ConversationReturnDto
    {
        public Guid ConversationId { get; set; }

        public string OtherUserId { get; set; } = null!;

        public string OtherUserName { get; set; } = null!;

        public string? LastMessage { get; set; }

        public DateTime? LastMessageTime { get; set; }

        public int UnreadCount { get; set; }
    }
}
