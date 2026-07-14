using Casino.Domain.Entities;

namespace Casino.Infrastructure.Database.Seeding
{
    internal class GameHistoryInit
    {
        public IList<GameHistory> GetGameHistories()
        {
            IList<GameHistory> gameHistories = new List<GameHistory>();

            gameHistories.Add(new GameHistory()
            {
                Id = 1,
                UserId = 1,
                GameId = 1,
                BetAmount = 50,
                Result = "Win",
                WinAmount = 100
            });

            gameHistories.Add(new GameHistory()
            {
                Id = 2,
                UserId = 2,
                GameId = 2,
                BetAmount = 50,
                Result = "Lose",
                WinAmount = 0
            });

            gameHistories.Add(new GameHistory()
            {
                Id = 3,
                UserId = 2,
                GameId = 3,
                BetAmount = 5,
                Result = "Win",
                WinAmount = 15
            });

            return gameHistories;
        }
    }
}
