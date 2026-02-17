using Microsoft.EntityFrameworkCore;
using CreditScoring.Domain.Entities;

namespace CreditScoring.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LoanRequest>();

        entity.ToTable("LoanRequests");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.FullName)
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(x => x.IIN)
            .HasMaxLength(12)
            .IsRequired();

        entity.Property(x => x.Status)
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.MonthlyIncome)
            .HasPrecision(18, 2);

        entity.Property(x => x.RequestedAmount)
            .HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}
