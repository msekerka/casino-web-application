using Casino.Domain.Entities;

namespace Casino.Application.ViewModels
{
    public class GameTokenViewModel
    {
        public IList<Game> Games { get; set; } = new List<Game>();
        public IList<Token>? Tokens { get; set; }
    }
}
