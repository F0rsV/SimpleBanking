using Moq;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Domain;
using SimpleBanking.Core.Errors;
using SimpleBanking.Core.Services;

namespace SimpleBanking.UnitTests.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<IAccountRepository> _repo = new();
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly AccountService _service;

        public AccountServiceTests()
        {
            _service = new AccountService(_repo.Object, _uow.Object);
        }

        [Fact]
        public async Task CreateAccountAsync_ValidRequest_ReturnsAccountResponse()
        {
            var req = new CreateAccountRequest("John", "A1", 100);
            _repo.Setup(r => r.GetByNumberAsync("A1", It.IsAny<CancellationToken>()))
                 .ReturnsAsync((Account?)null);

            var result = await _service.CreateAccountAsync(req, CancellationToken.None);

            Assert.Equal("A1", result.AccountNumber);
            Assert.Equal(100, result.Balance);
            _repo.Verify(r => r.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
            _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAccountAsync_NegativeInitialBalance_ThrowsValidationException()
        {
            var req = new CreateAccountRequest("John", "A1", -10);
            await Assert.ThrowsAsync<DomainValidationException>(() => _service.CreateAccountAsync(req, default));
        }

        [Fact]
        public async Task CreateAccountAsync_DuplicateAccount_ThrowsConflictException()
        {
            var req = new CreateAccountRequest("John", "A1", 50);
            _repo.Setup(r => r.GetByNumberAsync("A1", default))
                 .ReturnsAsync(new Account { AccountNumber = "A1", OwnerName = "John" });

            await Assert.ThrowsAsync<DomainConflictException>(() => _service.CreateAccountAsync(req, default));
        }

        [Fact]
        public async Task GetByNumberAsync_ExistingAccount_ReturnsResponse()
        {
            var acc = new Account { AccountNumber = "A1", OwnerName = "John" };
            _repo.Setup(r => r.GetByNumberAsync("A1", default)).ReturnsAsync(acc);

            var result = await _service.GetByNumberAsync("A1", default);
            Assert.Equal("A1", result.AccountNumber);
        }

        [Fact]
        public async Task GetByNumberAsync_NotFound_ThrowsEntityNotFound()
        {
            _repo.Setup(r => r.GetByNumberAsync("A1", default)).ReturnsAsync((Account?)null);
            await Assert.ThrowsAsync<EntityNotFoundException>(() => _service.GetByNumberAsync("A1", default));
        }

        [Fact]
        public async Task ListAsync_WhenCalled_ReturnsMappedResponses()
        {
            _repo.Setup(r => r.ListAsync(default)).ReturnsAsync(new List<Account>
        {
            new Account { AccountNumber = "A1", OwnerName = "John" }
        });

            var result = await _service.ListAsync(default);

            Assert.Single(result);
            Assert.Equal("A1", result[0].AccountNumber);
        }
    }
}
