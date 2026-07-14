using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Casino.Application.Abstraction;
using Casino.Infrastructure.Identity;

namespace Casino.Application.Implementation
{
    public class SecurityService : ISecurityService
    {
        UserManager<User> userManager;

        public SecurityService(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }

        public Task<User> GetCurrentUser(ClaimsPrincipal principal)
        {
            return userManager.GetUserAsync(principal);
        }
    }
}
