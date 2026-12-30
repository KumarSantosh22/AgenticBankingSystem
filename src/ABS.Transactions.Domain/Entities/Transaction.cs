using App.Repository.Npgsql.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Transactions.Domain.Entities
{
    public class Transaction : IEntity<Guid>, IAuditable, ISoftDeletable
    {
        public required Guid Id { get; set; }
        public required Guid AccountId { get; set; }
        public decimal Amount { get; set; }
        public required string Currency { get; set; }
        public required string TransactionType { get; set; }
        public required string Status { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedAt { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}
