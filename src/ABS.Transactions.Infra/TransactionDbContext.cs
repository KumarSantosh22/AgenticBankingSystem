using App.Repository.Npgsql.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ABS.Transactions.Infra
{
    public class TransactionDbContext : AppDbContext
    {
        public TransactionDbContext(DbContextOptions<TransactionDbContext> options)
            : base(options)
        {
        }

        public DbSet<Domain.Entities.Transaction> Transactions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Domain.Entities.Transaction>(entity =>
            {
                entity.ToTable("transactions", "public");
                entity.HasKey(transaction => transaction.Id);
                entity.HasIndex(transaction => new { transaction.AccountId, transaction.TransactionDate });

                entity.Property(transaction => transaction.AccountId).IsRequired();
                entity.Property(transaction => transaction.Amount).IsRequired().HasPrecision(18, 2);
                entity.Property(transaction => transaction.Currency).IsRequired().HasMaxLength(10);
                entity.Property(transaction => transaction.TransactionType).IsRequired().HasMaxLength(50);
                entity.Property(transaction => transaction.Status).IsRequired().HasMaxLength(50);
                entity.Property(transaction => transaction.Description).HasMaxLength(500);
                entity.Property(transaction => transaction.TransactionDate).IsRequired();
                entity.Property(transaction => transaction.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(transaction => transaction.ModifiedAt)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
