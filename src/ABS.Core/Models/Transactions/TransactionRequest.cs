using System.ComponentModel.DataAnnotations;

namespace ABS.Core.Models.Transactions
{
    public class TransactionRequest
    {
        public required Guid Id { get; set; }
        public required Guid AccountId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public required decimal Amount { get; set; }

        [StringLength(10, MinimumLength = 3)]
        public required string Currency { get; set; }

        [StringLength(50, MinimumLength = 1)]
        public required string TransactionType { get; set; }

        [StringLength(50, MinimumLength = 1)]
        public required string Status { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public required DateTime TransactionDate { get; set; }
    }
}
