using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Core.Services
{
    public class BankingService : IBankingService
    {
        private readonly IAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;

        public BankingService(IAccountRepository accounts, ITransactionRepository transactions)
        {
            _accounts = accounts;
            _transactions = transactions;
        }

        public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest req, CancellationToken ct)
        {
            if (req.InitialBalance < 0) throw new DomainValidationException("Initial balance cannot be negative.");

            if (string.IsNullOrWhiteSpace(req.AccountNumber)) throw new DomainValidationException("Account number required.");

            var existingAccount = await _accounts.GetByNumberAsync(req.AccountNumber, ct);
            if (existingAccount is not null) throw new DomainConflictException($"Account {req.AccountNumber} already exists.");

            var newAccount = new Account
            {
                AccountNumber = req.AccountNumber,
                OwnerName = req.OwnerName,
                Currency = req.Currency,
                Balance = req.InitialBalance
            };
            await _accounts.AddAsync(newAccount, ct);

            if (req.InitialBalance > 0)
            {
                await _transactions.AddAsync(new Transaction
                {
                    AccountId = newAccount.Id,
                    Type = TransactionType.Deposit,
                    Amount = req.InitialBalance,
                    Description = "Initial deposit"
                }, ct);
            }

            await _accounts.SaveChangesAsync(ct);
            return AccountResponse.From(newAccount);
        }

        public async Task<AccountResponse> GetByNumberAsync(string accountNumber, CancellationToken ct)
        {
            var account = await _accounts.GetByNumberAsync(accountNumber, ct) 
                ?? throw new EntityNotFoundException($"Account {accountNumber} not found.");

            return AccountResponse.From(account);
        }

        public async Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct)
        {
            var accounts = await _accounts.ListAsync(ct);
            return accounts.Select(AccountResponse.From).ToList();
        }

        public async Task<AccountResponse> DepositAsync(string accountNumber, decimal amount, CancellationToken ct)
        {
            if (amount <= 0) throw new DomainValidationException("Amount must be positive.");

            var account = await _accounts.GetByNumberAsync(accountNumber, ct) 
                ?? throw new EntityNotFoundException($"Account {accountNumber} not found.");

            account.Balance += amount;
            account.UpdatedAt = DateTime.UtcNow;

            await _transactions.AddAsync(new Transaction { AccountId = account.Id, Type = TransactionType.Deposit, Amount = amount }, ct);
            await _accounts.SaveChangesAsync(ct);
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
            await _accounts.SaveChangesAsync(ct);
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

            await _accounts.SaveChangesAsync(ct);
        }
    }
}
