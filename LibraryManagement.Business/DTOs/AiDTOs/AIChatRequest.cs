namespace LibraryManagement.Business.DTOs.AiDTOs
{
    public class AIChatRequest
    {
        public string Message { get; set; }

        public List<AIChatMessage> History { get; set; } = new();
    }

    public class AIChatMessage
    {
        public string Role { get; set; }

        public string Content { get; set; }
    }
}
