using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;

namespace Casino.Application.Implementation
{
    public class GameAppService : IGameAppService
    {
        CasinoDbContext _casinoDbContext;

        public GameAppService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public IList<Game> Select()
        {
            return _casinoDbContext.Games.ToList();
        }
        public void Add(Game game)
        {
            _casinoDbContext.Games.Add(game);
            _casinoDbContext.SaveChanges();
        }

        public bool Delete(int id)
        {
            bool deleted = false;

            Game? game = _casinoDbContext.Games.FirstOrDefault(g => g.Id == id);

            if (game != null)
            {
                _casinoDbContext.Games.Remove(game);
                _casinoDbContext.SaveChanges();
                deleted = true;
            }

            return deleted;
        }
    }
}
