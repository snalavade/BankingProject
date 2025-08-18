
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Linq; // Added missing dependency
using Demo.Application.Interfaces;
using Demo.Application.Services;
using Newtonsoft.Json; // Added missing dependency
using Demo.Domain.Models; // Added missing dependency for Transaction model

namespace Demo.Adapters.WebApi.Controllers
{
    [ApiController] // Corrected attribute from TransactionsController to ApiController
    [Route("Transactions/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _transactionsService;

        public TransactionsController(ITransactionsService transactionsService)
        {
            _transactionsService = transactionsService; // Corrected variable name
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var transactions = await _transactionsService.GetAllTransactionsAsync(); // Corrected variable name
            
            if (transactions == null || !transactions.Any())
            {
                return NotFound();
            }

            var response = JsonConvert.SerializeObject(transactions);
            return Ok(response);
        }

        [HttpPost]
        [Route("transactions")]
        public IActionResult CreateTransaction([FromBody] Transaction transaction)
        {
            if (transaction == null)
            {
                return BadRequest("Transaction cannot be null.");
            }

            var result = _transactionsService.CreateTransaction(transaction); // Corrected variable name
            if (result == null)
            {
                return BadRequest("Failed to create transaction.");
            }

            return CreatedAtAction(nameof(GetTransactionById), new { transactionId = result.Id }, result); // Corrected route parameter name
        }

        [HttpGet("{transactionId}")]
        public async Task<IActionResult> GetTransactionById(string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
            {
                return BadRequest("Transaction ID cannot be null or empty.");
            }

            var transaction = await _transactionsService.GetTransactionByIdAsync(transactionId); // Corrected variable name

            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }
    }
}
