using FluentAssertions;
using NSubstitute;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.UnitTests
{
    public class BankingServiceTests
    {
        private readonly IAccountRepository _accounts = Substitute.For<IAccountRepository>();
        private readonly ITransactionRepository _transactions = Substitute.For<ITransactionRepository>();
        private readonly IBankingService _bankingService;

        public BankingServiceTests()
        {
            _bankingService = new BankingService(_accounts, _transactions);
        }

        [Fact]
        public async Task CreateAccount_InitialDeposit_Succeeds()
        {
            _accounts.GetByNumberAsync("A-001", Arg.Any<CancellationToken>()).Returns((Account?)null);

            var response = await _bankingService.CreateAccountAsync(new CreateAccountRequest("Alice", "A-001", 100m, "USD"), CancellationToken.None);

            response.Balance.Should().Be(100m);
            await _accounts.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Withdraw_InsufficientFunds_Fails()
        {
            _accounts.GetByNumberAsync("A-002", Arg.Any<CancellationToken>())
                .Returns(new Account
            {
                OwnerName = "Alice",
                AccountNumber = "A-002",
                Balance = 10m
            });

            var responce = async () => await _bankingService.WithdrawAsync("A-002", 50m, CancellationToken.None);
            await responce.Should().ThrowAsync<DomainValidationException>().WithMessage("*Insufficient*");
        }

        [Fact]
        public async Task Transfer_UpdatesBothAccounts()
        {
            var accountFrom = new Account
            {
                OwnerName = "Alicia",
                AccountNumber = "A-100",
                Balance = 200m
            };

            var accountTo = new Account
            {
                OwnerName = "Verso",
                AccountNumber = "A-200",
                Balance = 10m
            };

            _accounts.GetByNumberAsync("A-100", Arg.Any<CancellationToken>()).Returns(accountFrom);
            _accounts.GetByNumberAsync("A-200", Arg.Any<CancellationToken>()).Returns(accountTo);

            await _bankingService.TransferAsync("A-100", "A-200", 50m, CancellationToken.None);

            accountFrom.Balance.Should().Be(150m);
            accountTo.Balance.Should().Be(60m);
            await _accounts.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
    }
}
