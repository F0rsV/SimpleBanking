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
    }
}
