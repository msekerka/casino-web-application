using Casino.Domain.Entities;
using Casino.Infrastructure.Identity;

namespace Casino.Application.ViewModels
{
    public class AddTokenViewModel
    {
        public Token Token { get; set; }
        public IList<User> Users { get; set; }
    }

}
