using Casino.Application.ViewModels;
using Casino.Infrastructure.Identity.Enums;

namespace Casino.Application.Abstraction
{
    public interface IAccountService
    {
        Task<bool> Login(LoginViewModel vm);
        Task Logout();

        Task<string[]> Register(RegisterViewModel vm, params Roles[] roles);
    }
}
