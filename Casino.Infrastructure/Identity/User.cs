using Microsoft.AspNetCore.Identity;
using Casino.Domain.Entities.Interfaces;

namespace Casino.Infrastructure.Identity
{
    public class User : IdentityUser<int>, IUser<int>
    {
        public virtual int CurrentTokens { get; set; }

    }
}
