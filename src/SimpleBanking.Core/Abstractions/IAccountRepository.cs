using SimpleBanking.Core.Domain;

namespace SimpleBanking.Core.Abstractions
{
    public interface IAccountRepository
    {
        Task<Account?> GetByNumberAsync(string accountNumber, CancellationToken ct);
        Task<List<Account>> ListAsync(CancellationToken ct);
        Task AddAsync(Account account, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
