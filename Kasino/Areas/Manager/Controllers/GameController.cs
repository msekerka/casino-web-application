using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Casino.Infrastructure.Identity.Enums;

namespace Casino.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles = nameof(Roles.Manager))]
    public class GameController : Controller
    {
        IGameAppService _gameAppService;

        public GameController(IGameAppService gameAppService)
        {
            _gameAppService = gameAppService;
        }

        public IActionResult Select()
        {
            IList<Game> games = _gameAppService.Select();
            return View(games);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Game game)
        {
            if (ModelState.IsValid)
            {
                _gameAppService.Add(game);

                return RedirectToAction(nameof(GameController.Select));
            }

            return View(game);
        }

        public IActionResult Delete(int id)
        {
            bool deleted = _gameAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(GameController.Select));
            }
            else
                return NotFound();
        }
    }
}
