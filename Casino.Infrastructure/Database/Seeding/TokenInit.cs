using Casino.Domain.Entities;

namespace Casino.Infrastructure.Database.Seeding
{
    internal class TokenInit
    {
        public IList<Token> GetTokens()
        {
            IList<Token> tokens = new List<Token>();

            tokens.Add(new Token()
            {
                Id = 1,
                UserId = 1,
                Amount = 10,
                Type = "Withdraw"
            });

            tokens.Add(new Token()
            {
                Id = 2,
                UserId = 2,
                Amount = 100,
                Type = "Deposit"
            });

            tokens.Add(new Token()
            {
                Id = 3,
                UserId = 3,
                Amount = 30,
                Type = "Withdraw"
            });

            return tokens;
        }
    }
}
