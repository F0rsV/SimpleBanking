using Moq;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services;

namespace SimpleBanking.UnitTests.Services
{
    public class TransactionServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactions = new();
        private readonly Mock<IAccountRepository> _accounts = new();
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly TransactionService _service;

        public TransactionServiceTests()
        {
            _service = new TransactionService(_transactions.Object, _accounts.Object, _uow.Object);
        }

        [Fact]
        public async Task DepositAsync_ValidData_IncreasesBalanceAndSaves()
        {
            var acc = new Account { Id = Guid.NewGuid(), AccountNumber = "A1", OwnerName = "John", Balance = 100 };
            _accounts.Setup(r => r.GetByNumberAsync("A1", default)).ReturnsAsync(acc);

            var result = await _service.DepositAsync("A1", 50, default);

            Assert.Equal(150, result.Balance);
            _transactions.Verify(t => t.AddAsync(It.IsAny<Transaction>(), default), Times.Once);
            _uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task DepositAsync_NegativeAmount_ThrowsValidation()
        {
            await Assert.ThrowsAsync<DomainValidationException>(() => _service.DepositAsync("A1", -5, default));
        }

        [Fact]
        public async Task WithdrawAsync_InsufficientFunds_ThrowsValidation()
        {
            var acc = new Account { Id = Guid.NewGuid(), AccountNumber = "A1", OwnerName = "John", Balance = 20 };
            _accounts.Setup(r => r.GetByNumberAsync("A1", default)).ReturnsAsync(acc);

            await Assert.ThrowsAsync<DomainValidationException>(() => _service.WithdrawAsync("A1", 50, default));
        }

        [Fact]
        public async Task WithdrawAsync_ValidData_DecreasesBalanceAndSaves()
        {
            var acc = new Account { Id = Guid.NewGuid(), AccountNumber = "A1", OwnerName = "John", Balance = 200 };
            _accounts.Setup(r => r.GetByNumberAsync("A1", default)).ReturnsAsync(acc);

            var result = await _service.WithdrawAsync("A1", 100, default);

            Assert.Equal(100, result.Balance);
            _transactions.Verify(t => t.AddAsync(It.IsAny<Transaction>(), default), Times.Once);
        }

        [Fact]
        public async Task TransferAsync_SameAccount_ThrowsValidation()
        {
            await Assert.ThrowsAsync<DomainValidationException>(() => _service.TransferAsync("A1", "A1", 10, default));
        }

        [Fact]
        public async Task TransferAsync_ValidAccounts_ExecutesTransactionScope()
        {
            var acc1 = new Account { Id = Guid.NewGuid(), AccountNumber = "A1", OwnerName = "John", Balance = 100 };
            var acc2 = new Account { Id = Guid.NewGuid(), AccountNumber = "A2", OwnerName = "Verso", Balance = 50 };

            _accounts.Setup(a => a.GetByNumberAsync("A1", default)).ReturnsAsync(acc1);
            _accounts.Setup(a => a.GetByNumberAsync("A2", default)).ReturnsAsync(acc2);

            _uow.Setup(u => u.ExecuteInTransactionAsync(It.IsAny<Func<Task>>(), default))
                .Returns<Func<Task>, CancellationToken>((func, _) => func());

            await _service.TransferAsync("A1", "A2", 30, default);

            Assert.Equal(70, acc1.Balance);
            Assert.Equal(80, acc2.Balance);
        }
    }
}
