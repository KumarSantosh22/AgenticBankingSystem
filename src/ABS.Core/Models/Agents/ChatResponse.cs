namespace ABS.Core.Models.Agents
{
    public class ChatResponse
    {
        public Guid ChatId { get; set; }
        public Guid ResponseId { get; set; }
        public Guid UserId { get; set; }
        public required string Message { get; set; }
        public DateTime ResponseAt { get; set; }
    }
}
