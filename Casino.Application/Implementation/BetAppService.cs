using Microsoft.EntityFrameworkCore;
using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;


namespace Casino.Application.Implementation
{
    public class BetAppService : IBetAppService
    {
        CasinoDbContext _casinoDbContext;

        public BetAppService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public void Save(Bet bet)
        {
            _casinoDbContext.Bets.Add(bet);
            _casinoDbContext.SaveChanges();
        }
    }
}
