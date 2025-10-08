using Microsoft.AspNetCore.Mvc;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IBankingService _bankingService;

        public AccountsController(IBankingService bankingService) 
        {
            _bankingService = bankingService;
        }

        [HttpPost]
        public async Task<ActionResult<AccountResponse>> Create([FromBody] CreateAccountRequest req, CancellationToken ct)
        {
            return Ok(await _bankingService.CreateAccountAsync(req, ct));
        }

        [HttpGet("{accountNumber}")]
        public async Task<ActionResult<AccountResponse>> Get(string accountNumber, CancellationToken ct)
        {
            return await _bankingService.GetByNumberAsync(accountNumber, ct));
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AccountResponse>>> List(CancellationToken ct)
        {
            return Ok(await _bankingService.ListAsync(ct));
        }

        [HttpPost("{accountNumber}/deposit")]
        public async Task<ActionResult<AccountResponse>> Deposit(string accountNumber, [FromBody] DepositRequest req, CancellationToken ct)
        {
            return Ok(await _bankingService.DepositAsync(accountNumber, req.Amount, ct));
        }

        [HttpPost("{accountNumber}/withdraw")]
        public async Task<ActionResult<AccountResponse>> Withdraw(string accountNumber, [FromBody] WithdrawRequest req, CancellationToken ct)
        {
            return Ok(await _bankingService.WithdrawAsync(accountNumber, req.Amount, ct));
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequest req, CancellationToken ct)
        {
            await _bankingService.TransferAsync(req.FromAccountNumber, req.ToAccountNumber, req.Amount, ct);
            return NoContent();
        }
    }
}
