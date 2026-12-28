using App.Repository.Npgsql.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ABS.Accounts.Infra
{
    public class AccountsDbContext : AppDbContext
    {
        public AccountsDbContext(DbContextOptions<AccountsDbContext> options) : base(options)
        {
        }

        public DbSet<Domain.Entities.Account> Accounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Domain.Entities.Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AccountNumber)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.AccountType)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Balance)
                    .IsRequired()
                    .HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("UTCNOW()");
                entity.Property(e => e.ModifiedAt)
                    .IsRequired()
                    .HasDefaultValueSql("UTCNOW()");
            });
        }
    }
}
