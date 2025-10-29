using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Core.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactions;
        private readonly IAccountRepository _accounts;
        private readonly IUnitOfWork _unitOfWork;

        public TransactionService(ITransactionRepository transactions, IAccountRepository accounts, IUnitOfWork unitOfWork) 
        {
            _transactions = transactions;
            _accounts = accounts;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<TransactionResponse>> GetByAccountNumberAsync(string accountNumber, CancellationToken ct)
        {
            var transactions = await _transactions.GetByAccountNumberAsync(accountNumber, ct);
            return transactions.Select(TransactionResponse.From).ToList();
        }

        public async Task<AccountResponse> DepositAsync(string accountNumber, decimal amount, CancellationToken ct)
        {
            if (amount <= 0) throw new DomainValidationException("Amount must be positive.");

            var account = await _accounts.GetByNumberAsync(accountNumber, ct)
                ?? throw new EntityNotFoundException($"Account {accountNumber} not found.");

            account.Balance += amount;
            account.UpdatedAt = DateTime.UtcNow;

            await _transactions.AddAsync(new Transaction { AccountId = account.Id, Type = TransactionType.Deposit, Amount = amount }, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return AccountResponse.From(account);
        }

        public async Task<AccountResponse> WithdrawAsync(string accountNumber, decimal amount, CancellationToken ct)
        {
            if (amount <= 0) throw new DomainValidationException("Amount must be positive.");

            var account = await _accounts.GetByNumberAsync(accountNumber, ct)
                ?? throw new EntityNotFoundException($"Account {accountNumber} not found.");

            if (account.Balance < amount) throw new DomainValidationException("Insufficient funds.");

            account.Balance -= amount;
            account.UpdatedAt = DateTime.UtcNow;

            await _transactions.AddAsync(new Transaction { AccountId = account.Id, Type = TransactionType.Withdraw, Amount = amount }, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return AccountResponse.From(account);
        }

        public async Task TransferAsync(string fromAccountNumber, string toAccountNumber, decimal amount, CancellationToken ct)
        {
            if (fromAccountNumber == toAccountNumber) throw new DomainValidationException("Cannot transfer to the same account.");

            if (amount <= 0) throw new DomainValidationException("Amount must be positive.");

            var accountFrom = await _accounts.GetByNumberAsync(fromAccountNumber, ct)
                ?? throw new EntityNotFoundException($"Account {fromAccountNumber} not found.");

            var accountTo = await _accounts.GetByNumberAsync(toAccountNumber, ct)
                ?? throw new EntityNotFoundException($"Account {toAccountNumber} not found.");

            if (accountFrom.Balance < amount) throw new DomainValidationException("Insufficient funds.");


            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                accountFrom.Balance -= amount;
                accountFrom.UpdatedAt = DateTime.UtcNow;
                accountTo.Balance += amount;
                accountTo.UpdatedAt = DateTime.UtcNow;

                await _transactions.AddAsync(new Transaction
                {
                    AccountId = accountFrom.Id,
                    Type = TransactionType.TransferOut,
                    Amount = amount,
                    RelatedAccountId = accountTo.Id
                }, ct);

                await _transactions.AddAsync(new Transaction
                {
                    AccountId = accountTo.Id,
                    Type = TransactionType.TransferIn,
                    Amount = amount,
                    RelatedAccountId = accountFrom.Id
                }, ct);

            }, ct);
        }
    }
}
