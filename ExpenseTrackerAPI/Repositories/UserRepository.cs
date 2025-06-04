using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly DataContext _context;

        public UserRepository(DataContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public User? GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email must be provided", nameof(email));

            var normalizedEmail = email.ToLower();
            return _context.Users
                           .AsNoTracking()
                           .FirstOrDefault(user => user.Email.ToLower() == normalizedEmail);
        }

        public void SaveRefreshToken(Guid userId, string refreshToken)
        {
            var user = _context.Users.Find(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public Guid? GetUserIdByRefreshToken(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new ArgumentException("Refresh token must be provided", nameof(refreshToken));

            var user = _context.Users
                               .AsNoTracking()
                               .FirstOrDefault(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiryTime > DateTime.UtcNow);

            return user?.Id;
        }
    }
}
