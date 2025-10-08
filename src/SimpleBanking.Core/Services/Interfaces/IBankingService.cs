using SimpleBanking.Core.Contracts;

namespace SimpleBanking.Core.Services.Interfaces
{
    public interface IBankingService
    {
        Task<AccountResponse> CreateAccountAsync(CreateAccountRequest req, CancellationToken ct);
        Task<AccountResponse> GetByNumberAsync(string accountNumber, CancellationToken ct);
        Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct);
        Task<AccountResponse> DepositAsync(string accountNumber, decimal amount, CancellationToken ct);
        Task<AccountResponse> WithdrawAsync(string accountNumber, decimal amount, CancellationToken ct);
        Task TransferAsync(string fromAccountNumber, string toAccountNumber, decimal amount, CancellationToken ct);
    }
}
