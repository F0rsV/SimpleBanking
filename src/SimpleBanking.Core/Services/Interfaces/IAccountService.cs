using SimpleBanking.Core.Contracts;

namespace SimpleBanking.Core.Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountResponse> CreateAccountAsync(CreateAccountRequest req, CancellationToken ct);
        Task<AccountResponse> GetByNumberAsync(string accountNumber, CancellationToken ct);
        Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct);
    }
}
