
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.IRepositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User? GetUserByEmail(string email);
        void SaveRefreshToken(Guid userId, string refreshToken);
        Guid? GetUserIdByRefreshToken(string refreshToken);
    }
}
