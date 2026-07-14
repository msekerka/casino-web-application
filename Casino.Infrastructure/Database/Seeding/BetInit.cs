using Casino.Domain.Entities;

namespace Casino.Infrastructure.Database.Seeding
{
    internal class BetInit
 {
        public IList<Bet> GetBets()
        {
            IList<Bet> bets = new List<Bet>();

            bets.Add(new Bet()
            {
                Id = 1,
                UserId = 1,
                GameId = 1,
                Amount = 20,
                PotentialWin = 40,
                Status = "Win"
            });

            bets.Add(new Bet()
            {
                Id = 2,
                UserId = 2,
                GameId = 2,
                Amount = 40,
                PotentialWin = 80,
                Status = "Win"
            });

            bets.Add(new Bet()
            {
                Id = 3,
                UserId = 2,
                GameId = 3,
                Amount = 5,
                PotentialWin = 10,
                Status = "Lose"
            });

            return bets;
        }
    }
}
