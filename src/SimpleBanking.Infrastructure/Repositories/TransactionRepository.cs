using Microsoft.EntityFrameworkCore;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Domain;

namespace SimpleBanking.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BankingDbContext _db;

        public TransactionRepository(BankingDbContext db) 
        {
            _db = db;
        }

        public Task AddAsync(Transaction transaction, CancellationToken ct)
        {
            return _db.AddAsync(transaction, ct).AsTask();
        }

        public Task<List<Transaction>> GetByAccountNumberAsync(string accountNumber, CancellationToken ct)
        {
            return _db.Transactions
                .AsNoTracking()
                .Include(t => t.Account)
                .Where(t => t.Account.AccountNumber == accountNumber)
                .OrderByDescending(t => t.Timestamp)
                .ToListAsync(ct);
        }
    }
}
