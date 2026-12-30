using App.Repository.Npgsql.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Services.Domain.Entities
{
    public class Service : IEntity<Guid>, IAuditable, ISoftDeletable
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Category { get; set; }
        public string? Description { get; set; }
        public decimal MonthlyFee { get; set; }
        public required string Currency { get; set; }
        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedAt { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}
