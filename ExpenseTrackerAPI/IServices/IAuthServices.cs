
using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface IAuthServices
    {
        AuthDTO? Authenticate(string email, string password);
        string? GetNewAccessToken(string refreshToken);
    }
}
