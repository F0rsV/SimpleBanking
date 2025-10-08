using SimpleBanking.Core.Domain;

namespace SimpleBanking.Core.Abstractions
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction, CancellationToken ct);
    }
}
