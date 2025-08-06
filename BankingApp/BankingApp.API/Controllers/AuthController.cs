using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BankingApp.API.Authentication;
using BankingApp.API.Models;

namespace BankingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Employee employee)
        {
            var token = await _authService.Authenticate(employee.EmployeeName, employee.Password);
            if (token == null)
            {
                return Unauthorized();
            }
            return Ok(new { Token = token });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // Implement logout logic if necessary (e.g., invalidate token)
            return Ok(new { Message = "Logged out successfully" });
        }
    }
}