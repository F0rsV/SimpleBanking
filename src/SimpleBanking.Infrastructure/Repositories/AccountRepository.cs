using Microsoft.EntityFrameworkCore;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Domain;

namespace SimpleBanking.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankingDbContext _db;

        public AccountRepository(BankingDbContext db)
        {
            _db = db;
        }

        public Task<Account?> GetByNumberAsync(string accountNumber, CancellationToken ct)
        {
            return _db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumber, ct);
        }

        public Task<List<Account>> ListAsync(CancellationToken ct)
        {
            return _db.Accounts.AsNoTracking().OrderBy(a => a.AccountNumber).ToListAsync(ct);
        }

        public Task AddAsync(Account account, CancellationToken ct)
        {
            return _db.Accounts.AddAsync(account, ct).AsTask();
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
