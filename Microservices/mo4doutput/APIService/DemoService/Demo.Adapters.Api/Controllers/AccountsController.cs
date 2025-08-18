
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic; // Added for List<T>
using System.Linq; // Added for Any() and Select()
using Demo.Application.Interfaces;
using Demo.Application.Services;
using Demo.Domain.Models; // Added for Account model

namespace Demo.Adapters.WebApi.Controllers
{
    [ApiController] // Corrected attribute
    [Route("Accounts/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsService _accountsService;

        public AccountsController(IAccountsService accountsService)
        {
            _accountsService = accountsService;
        }

        [HttpGet("accounts")]
        public async Task<IActionResult> GetAccounts()
        {
            var accounts = await _accountsService.GetAllAccountsAsync(); // Fixed typo from _accountService to _accountsService
            
            if (accounts == null || !accounts.Any())
            {
                return NotFound();
            }

            var response = accounts.Select(a => new 
            {
                Id = a.Id,
                Name = a.Name,
                Balance = a.Balance
            });

            return Ok(response);
        }

        [HttpPost]
        [Route("accounts")]
        public async Task<IActionResult> CreateAccount([FromBody] Account account)
        {
            if (account == null)
            {
                return BadRequest("Account object is null.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdAccount = await _accountsService.CreateAccountAsync(account); // Fixed typo from _accountService to _accountsService
            
            if (createdAccount == null)
            {
                return StatusCode(500, "A problem happened while handling your request.");
            }

            return CreatedAtAction(nameof(GetAccountById), new { id = createdAccount.Id }, createdAccount);
        }

        [HttpGet("{accountId}")]
        public async Task<IActionResult> GetAccountById(int accountId)
        {
            var account = await _accountsService.GetAccountByIdAsync(accountId); // Fixed typo from _accountService to _accountsService
            
            if (account == null)
            {
                return NotFound();
            }
            
            return Ok(account);
        }

        [HttpPut("{accountId}")]
        public async Task<IActionResult> UpdateAccount(int accountId, [FromBody] Account account)
        {
            if (account == null || account.Id != accountId)
            {
                return BadRequest("Invalid account data.");
            }

            var result = await _accountsService.UpdateAccountAsync(accountId, account); // Fixed typo from _accountService to _accountsService
            
            if (result.IsSuccess)
            {
                return Ok(result.Account);
            }

            return NotFound("Account not found.");
        }

        [HttpDelete("{accountId}")]
        public async Task<IActionResult> DeleteAccount(int accountId)
        {
            var result = await _accountsService.DeleteAccountAsync(accountId); // Fixed typo from _accountService to _accountsService
            
            if (!result)
            {
                return NotFound();
            }
            
            return NoContent();
        }
    }
}
