using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database;

namespace Casino.Application.Implementation
{
    public class TokenAppService : ITokenAppService
    {
        CasinoDbContext _casinoDbContext;

        public TokenAppService(CasinoDbContext casinoDbContext)
        {
            _casinoDbContext = casinoDbContext;
        }

        public IList<Token> Select()
        {
            return _casinoDbContext.Tokens.ToList();
        }
        public void Add(Token token)
        {
            token.Date = DateTime.Now;
            _casinoDbContext.Tokens.Add(token);
            _casinoDbContext.SaveChanges();
        }

        public bool Delete(int id)
        {
            bool deleted = false;

            Token? token
                = _casinoDbContext.Tokens.FirstOrDefault(tok => tok.Id == id);

            if (token != null)
            {
                _casinoDbContext.Tokens.Remove(token);
                _casinoDbContext.SaveChanges();
                deleted = true;
            }

            return deleted;
        }

    }
}
