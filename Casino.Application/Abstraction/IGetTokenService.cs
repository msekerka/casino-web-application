using Casino.Infrastructure.Identity;

namespace Casino.Application.Abstraction
{
    public interface IGetTokenService
    {
        int GetCurrentTokens(User user);
        void AddTokens(int userId, int amount);
    }
}
