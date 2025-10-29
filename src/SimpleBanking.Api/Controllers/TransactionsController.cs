using Microsoft.AspNetCore.Mvc;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Api.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService) 
        {
            _transactionService = transactionService;
        }


        [HttpGet("{accountNumber}/transactions")]
        public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> List(string accountNumber, CancellationToken ct)
        {
            return Ok(await _transactionService.GetByAccountNumberAsync(accountNumber, ct));
        }

        [HttpPost("{accountNumber}/deposit")]
        public async Task<ActionResult<AccountResponse>> Deposit(string accountNumber, [FromBody] DepositRequest req, CancellationToken ct)
        {
            return Ok(await _transactionService.DepositAsync(accountNumber, req.Amount, ct));
        }

        [HttpPost("{accountNumber}/withdraw")]
        public async Task<ActionResult<AccountResponse>> Withdraw(string accountNumber, [FromBody] WithdrawRequest req, CancellationToken ct)
        {
            return Ok(await _transactionService.WithdrawAsync(accountNumber, req.Amount, ct));
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequest req, CancellationToken ct)
        {
            await _transactionService.TransferAsync(req.FromAccountNumber, req.ToAccountNumber, req.Amount, ct);
            return NoContent();
        }
    }
}
