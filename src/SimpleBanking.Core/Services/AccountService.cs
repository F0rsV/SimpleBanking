using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Core.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accounts;
        private readonly IUnitOfWork _unitOfWork;

        public AccountService(IAccountRepository accounts, IUnitOfWork unitOfWork) 
        {
            _accounts = accounts;
            _unitOfWork = unitOfWork;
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
            await _unitOfWork.SaveChangesAsync(ct);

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
    }
}
