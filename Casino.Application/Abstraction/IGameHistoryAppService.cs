using Casino.Domain.Entities;

namespace Casino.Application.Abstraction
{
    public interface IGameHistoryAppService
    {
        IList<GameHistory> Select();
        IList<GameHistory> SelectByUserId(int userId);
        bool Delete(int id);
        void Add(GameHistory gameHistory);
    }
}
