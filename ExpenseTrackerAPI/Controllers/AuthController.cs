using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IUserServices _userServices;

        public AuthController(IAuthServices authService, IUserServices userServices)
        {
            _authServices = authService ?? throw new ArgumentNullException(nameof(authService));
            _userServices = userServices ?? throw new ArgumentNullException(nameof(userServices));
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] DTO.LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Invalid request payload.");

            var authResponse = _authServices.Authenticate(request.Email, request.Password);
            if (authResponse == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            return Ok(authResponse);
        }

        [HttpPost("refresh-token")]
        public IActionResult RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new ArgumentException("Invalid request payload.");

            var newAccessToken = _authServices.GetNewAccessToken(request.RefreshToken);
            if (newAccessToken == null)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            return Ok(new { AccessToken = newAccessToken });
        }

        [Authorize]
        [HttpGet("user/{id}")]
        public IActionResult GetUserById(Guid id)
        {
            var user = _userServices.GetById(id);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return Ok(user);
        }
    }
}
