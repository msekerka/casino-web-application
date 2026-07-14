using Casino.Application.ViewModels;

namespace Casino.Application.Abstraction
{
    public interface IHomeService
    {
        GameTokenViewModel GetIndexViewModel();
    }
}
