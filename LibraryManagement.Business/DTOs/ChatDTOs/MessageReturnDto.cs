namespace LibraryManagement.Business.DTOs.ChatDTOs
{
    public class MessageReturnDto
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }

        public string SenderId { get; set; } = null!;

        public string Text { get; set; } = null!;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }
    }
}
