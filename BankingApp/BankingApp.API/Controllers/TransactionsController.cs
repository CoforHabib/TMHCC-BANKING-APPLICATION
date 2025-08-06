using Microsoft.AspNetCore.Mvc;
using BankingApp.API.Models;
using System.Threading.Tasks;

namespace BankingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        // POST api/transactions/credit
        [HttpPost("credit")]
        public async Task<IActionResult> Credit([FromBody] Transaction transaction)
        {
            // Logic to credit the account
            return Ok();
        }

        // POST api/transactions/debit
        [HttpPost("debit")]
        public async Task<IActionResult> Debit([FromBody] Transaction transaction)
        {
            // Logic to debit the account
            return Ok();
        }

        // POST api/transactions/transfer
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] Transaction transaction)
        {
            // Logic to transfer between accounts
            return Ok();
        }
    }
}