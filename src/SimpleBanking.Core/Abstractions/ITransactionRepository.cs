using SimpleBanking.Core.Domain;

namespace SimpleBanking.Core.Abstractions
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction, CancellationToken ct);
        Task<List<Transaction>> GetByAccountNumberAsync(string accountNumber, CancellationToken ct);
    }
}
