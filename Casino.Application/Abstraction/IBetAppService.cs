using Casino.Domain.Entities;

namespace Casino.Application.Abstraction
{
    public interface IBetAppService
    {
        void Save(Bet bet);
    }
}
