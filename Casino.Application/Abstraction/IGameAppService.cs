using Casino.Domain.Entities;

namespace Casino.Application.Abstraction
{
    public interface IGameAppService
    {
        IList<Game> Select();
        void Add(Game game);
        bool Delete(int id);
    }
}
