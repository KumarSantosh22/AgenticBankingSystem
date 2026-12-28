using App.Repository.Npgsql.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Accounts.Domain.Entities
{
    public class Account : IEntity<Guid>, IAuditable, ISoftDeletable
    {
        public required Guid Id { get; set; }
        public required Guid AppuserId { get; set; }

        public required string AccountNumber { get; set; }
        public long Balance { get; set; }
        public required string Currency { get; set; }
        public string AccountType { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedAt { get; set; }

        public bool IsDeleted { get ; set; }
        public DateTime? DeletedOn { get; set; }
    }
}
