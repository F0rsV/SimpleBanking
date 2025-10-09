using FluentAssertions;
using NSubstitute;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Services;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.UnitTests
{
    public class AccountServiceTests
    {
        private readonly IAccountService _accountService;
        private readonly IAccountRepository _accounts = Substitute.For<IAccountRepository>();

        public AccountServiceTests() 
        {
            _accountService = new AccountService(_accounts);
        }

        [Fact]
        public async Task CreateAccount_InitialDeposit_Succeeds()
        {
            _accounts.GetByNumberAsync("A-001", Arg.Any<CancellationToken>()).Returns((Account?)null);

            var response = await _accountService.CreateAccountAsync(new CreateAccountRequest("Alice", "A-001", 100m, "USD"), CancellationToken.None);

            response.Balance.Should().Be(100m);
            await _accounts.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
    }
}
