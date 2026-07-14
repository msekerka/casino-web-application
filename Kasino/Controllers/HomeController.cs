using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Casino.Application.Abstraction;
using Casino.Application.ViewModels;
using Kasino.Models;

namespace Kasino.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        IHomeService _homeService;

        public HomeController(ILogger<HomeController> logger, IHomeService homeService)
        {
            _logger = logger;
            _homeService = homeService;
        }

        public IActionResult Index()
        {
            GameTokenViewModel viewModel = _homeService.GetIndexViewModel();
            return View(viewModel);
        }
        public IActionResult Kotky()
        {
            GameTokenViewModel viewModel = _homeService.GetIndexViewModel();
            return View(viewModel);
        }

        public IActionResult Ruleta()
        {
            GameTokenViewModel viewModel = _homeService.GetIndexViewModel();
            return View(viewModel);
        }
        public IActionResult JackBlack()
        {
            GameTokenViewModel viewModel = _homeService.GetIndexViewModel();
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
