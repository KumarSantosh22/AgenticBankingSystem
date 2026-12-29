namespace ABS.Core.Models.Agents
{
    public class ChatRequest
    {
        public Guid ChatId { get; set; }
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
        public required string Message { get; set; }
        public DateTime RequestedAt { get; set; }

    }
}
