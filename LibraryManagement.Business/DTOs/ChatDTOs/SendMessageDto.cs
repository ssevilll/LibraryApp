namespace LibraryManagement.Business.DTOs.ChatDTOs
{
    public class SendMessageDto
    {
        public Guid ConversationId { get; set; }

        public string Text { get; set; } = null!;
    }
}
