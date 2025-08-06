using Microsoft.AspNetCore.Mvc;
using BankingApp.API.Models;
using BankingApp.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BankingApp.API.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly BankingDbContext _context;

        public AccountsController(BankingDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount([FromBody] Account account)
        {
            if (account == null)
            {
                return BadRequest("Account data is null.");
            }

            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ShowUserAccount), new { accountNo = account.AccountNo }, account);
        }

        [HttpDelete("delete/{accountNo}")]
        public async Task<IActionResult> DeleteAccount(string accountNo)
        {
            var account = await _context.Accounts.FindAsync(accountNo);
            if (account == null)
            {
                return NotFound();
            }

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{accountNo}")]
        public async Task<IActionResult> ShowUserAccount(string accountNo)
        {
            var account = await _context.Accounts.FindAsync(accountNo);
            if (account == null)
            {
                return NotFound();
            }

            return Ok(account);
        }
    }
}