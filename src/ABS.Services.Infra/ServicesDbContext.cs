using App.Repository.Npgsql.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ABS.Services.Infra
{
    public class ServicesDbContext : AppDbContext
    {
        public ServicesDbContext(DbContextOptions<ServicesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Domain.Entities.Service> Services { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Domain.Entities.Service>(entity =>
            {
                entity.ToTable("services", "public");
                entity.HasKey(service => service.Id);
                entity.HasIndex(service => new { service.Category, service.IsActive });

                entity.Property(service => service.Name).IsRequired().HasMaxLength(100);
                entity.Property(service => service.Category).IsRequired().HasMaxLength(50);
                entity.Property(service => service.Description).HasMaxLength(500);
                entity.Property(service => service.MonthlyFee).IsRequired().HasPrecision(18, 2);
                entity.Property(service => service.Currency).IsRequired().HasMaxLength(3);
                entity.Property(service => service.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(service => service.ModifiedAt)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
