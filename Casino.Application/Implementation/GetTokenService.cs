using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;
using Casino.Infrastructure.Identity;

namespace Casino.Application.Implementation
{
    public class GetTokenService : IGetTokenService
    {
        CasinoDbContext _casinoDbContext;

        public GetTokenService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public int GetCurrentTokens(User user)
        {
            return user.CurrentTokens;
        }

        public void AddTokens(int userId, int amount)
        {
            var user = _casinoDbContext.Users.Find(userId);
            if (user == null) return;

            user.CurrentTokens += amount;

            _casinoDbContext.Users.Update(user);
            _casinoDbContext.SaveChanges();
        }

    }
}
