using Casino.Domain.Entities;
using Casino.Infrastructure.Identity;

namespace Casino.Application.Abstraction
{
    public interface IUserAppService
    {
        IList<User> Select();
        bool Delete(int id);
    }
}
