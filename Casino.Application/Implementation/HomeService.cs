using Casino.Application.ViewModels;
using Casino.Application.Abstraction;

namespace Casino.Application.Implementation
{
    public class HomeService : IHomeService
    {
        ITokenAppService _tokenAppService;
        IGameAppService _gameAppService;

        public HomeService(ITokenAppService tokenAppService,
                           IGameAppService gameAppService)
        {
            _tokenAppService = tokenAppService;
            _gameAppService = gameAppService;
        }

        public GameTokenViewModel GetIndexViewModel()
        {
            GameTokenViewModel viewModel = new GameTokenViewModel();
            viewModel.Tokens = _tokenAppService.Select();
            viewModel.Games = _gameAppService.Select();
            return viewModel;
        }
    }
}
