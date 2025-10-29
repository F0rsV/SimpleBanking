using Microsoft.EntityFrameworkCore;
using SimpleBanking.Core.Domain;

namespace SimpleBanking.Infrastructure
{
    public class BankingDbContext : DbContext
    {
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        public BankingDbContext(DbContextOptions<BankingDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Account>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountNumber).IsUnique();
                e.Property(x => x.AccountNumber).HasMaxLength(64).IsRequired();
                e.Property(x => x.OwnerName).HasMaxLength(200).IsRequired();
                e.Property(x => x.Currency).HasMaxLength(8).IsRequired();
                e.Property(x => x.Balance).HasColumnType("numeric(18,2)");

                e.HasMany(a => a.Transactions)
                    .WithOne(t => t.Account)
                    .HasForeignKey(t => t.AccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasMany(a => a.RelatedTransactions)
                    .WithOne(t => t.RelatedAccount)
                    .HasForeignKey(t => t.RelatedAccountId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<Transaction>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasColumnType("numeric(18,2)");
                e.HasIndex(x => new { x.AccountId, x.Timestamp });
            });
        }

    }
}
