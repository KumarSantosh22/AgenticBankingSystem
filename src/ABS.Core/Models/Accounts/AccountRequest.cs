namespace ABS.Core.Models.Accounts
{
    public class AccountRequest
    {
        public required Guid Id { get; set; }
        public required Guid AppuserId { get; set; }

        public required string AccountNumber { get; set; }
        public required long Balance { get; set; }
        public required string Currency { get; set; }
        public required string AccountType { get; set; }
    }
}
