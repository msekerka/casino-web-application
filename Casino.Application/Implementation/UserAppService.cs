using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;
using Casino.Infrastructure.Identity;

namespace Casino.Application.Implementation
{
    public class UserAppService : IUserAppService
    {
        CasinoDbContext _casinoDbContext;

        public UserAppService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public IList<User> Select()
        {
            return _casinoDbContext.Users.ToList();
        }

        public bool Delete(int id)
        {
            bool deleted = false;

            User? user = _casinoDbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                _casinoDbContext.Users.Remove(user);
                _casinoDbContext.SaveChanges();
                deleted = true;
            }

            return deleted;
        }
    }
}
