using SimpleBanking.Core.Contracts;

namespace SimpleBanking.Core.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<IReadOnlyList<TransactionResponse>> GetByAccountNumberAsync(string accountNumber, CancellationToken ct);
        Task<AccountResponse> DepositAsync(string accountNumber, decimal amount, CancellationToken ct);
        Task<AccountResponse> WithdrawAsync(string accountNumber, decimal amount, CancellationToken ct);
        Task TransferAsync(string fromAccountNumber, string toAccountNumber, decimal amount, CancellationToken ct);
    }
}
