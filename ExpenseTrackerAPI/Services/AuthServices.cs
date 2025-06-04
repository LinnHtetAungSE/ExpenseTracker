using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ExpenseTrackerAPI.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public AuthServices(IConfiguration configuration, IUserRepository userRepository)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public AuthDTO? Authenticate(string email, string password)
        {
            var user = _userRepository.GetUserByEmail(email);
            if (user == null || !PasswordHasher.VerifyPassword(password, user.Password))
                return null;

            var accessToken = GenerateAccessToken(user.Id, user.UserName, user.Email);
            var refreshToken = GenerateRefreshToken();

            _userRepository.SaveRefreshToken(user.Id, refreshToken);

            return new AuthDTO
            {
                User = new UserDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                },
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public string? GetNewAccessToken(string refreshToken)
        {
            var userId = _userRepository.GetUserIdByRefreshToken(refreshToken);
            if (userId == null)
                return null;

            var user = _userRepository.GetById(userId.Value);
            if (user == null)
                return null;

            return GenerateAccessToken(user.Id, user.UserName, user.Email);
        }

        private string GenerateAccessToken(Guid userId, string userName, string email)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Name, userName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }
    }
}
