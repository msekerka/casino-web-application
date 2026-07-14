using Casino.Domain.Entities;

namespace Casino.Application.Abstraction
{
    public interface ITokenAppService
    {
        IList<Token> Select();
    
        void Add(Token token);
        bool Delete(int id);

    }
}
