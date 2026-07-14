using Microsoft.EntityFrameworkCore;
using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;

namespace Casino.Application.Implementation
{
    public class GameHistoryAppService : IGameHistoryAppService
    {
        CasinoDbContext _casinoDbContext;

        public GameHistoryAppService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public IList<GameHistory> Select()
        {
            return _casinoDbContext.GameHistories                                  
                                   .Include(ghi => ghi.Game)
                                   .Include(ghi => ghi.User)
                                   .OrderBy(ghi => ghi.PlayedAt)
                                   .ToList();
        }
        public IList<GameHistory> SelectByUserId(int userId)
        {
            return _casinoDbContext.GameHistories
                .Where(ghi => ghi.UserId == userId)
                .OrderBy(ghi => ghi.GameId)
                .ToList();
        }
        public void Add(GameHistory gameHistory)
        {
            _casinoDbContext.GameHistories.Add(gameHistory);
            _casinoDbContext.SaveChanges();
            gameHistory.PlayedAt = DateTime.Now;
        }

        public bool Delete(int id)
        {
            bool deleted = false;

            GameHistory? gameHistory
                = _casinoDbContext.GameHistories.FirstOrDefault(gh => gh.Id == id);

            if (gameHistory != null)
            {
                _casinoDbContext.GameHistories.Remove(gameHistory);
                _casinoDbContext.SaveChanges();
                deleted = true;
            }

            return deleted;
        }
    }
}
