using System.Security.Claims;
using Casino.Infrastructure.Identity;

namespace Casino.Application.Abstraction
{
    public interface ISecurityService
    {
        Task<User> GetCurrentUser(ClaimsPrincipal principal);
    }
}
