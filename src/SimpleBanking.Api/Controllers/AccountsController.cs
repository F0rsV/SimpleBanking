using Microsoft.AspNetCore.Mvc;
using SimpleBanking.Core.Contracts;
using SimpleBanking.Core.Services.Interfaces;

namespace SimpleBanking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService) 
        {
            _accountService = accountService;
        }

        [HttpPost]
        public async Task<ActionResult<AccountResponse>> Create([FromBody] CreateAccountRequest req, CancellationToken ct)
        {
            return Ok(await _accountService.CreateAccountAsync(req, ct));
        }

        [HttpGet("{accountNumber}")]
        public async Task<ActionResult<AccountResponse>> Get(string accountNumber, CancellationToken ct)
        {
            return await _accountService.GetByNumberAsync(accountNumber, ct);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AccountResponse>>> List(CancellationToken ct)
        {
            return Ok(await _accountService.ListAsync(ct));
        }
    }
}
