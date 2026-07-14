using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Casino.Infrastructure.Identity.Enums;
using Casino.Application.Implementation;

namespace Casino.Areas.Player.Controllers
{
    [Area("Player")]
    [Authorize(Roles = nameof(Roles.Player))]
    public class GameHistoryController : Controller
    {
        IGameHistoryAppService _gameHistoryAppService;
        ISecurityService _securityService;


        public GameHistoryController(IGameHistoryAppService gameHistoryAppService, ISecurityService securityService)
        {
            _gameHistoryAppService = gameHistoryAppService;
            _securityService = securityService;
        }

        public IActionResult Select()
        {
            IList<GameHistory> gameHistories;

            if (User.IsInRole(nameof(Roles.Admin)) || User.IsInRole(nameof(Roles.Manager)))
            {
                gameHistories = _gameHistoryAppService.Select();
            }
            else
            {
                var user = _securityService.GetCurrentUser(User).Result;
                if (user == null)
                    return Unauthorized();

                gameHistories = _gameHistoryAppService.SelectByUserId(user.Id);
            }

            return View(gameHistories);
        }

        [HttpPost]
        public IActionResult Add(int gameId, int betAmount, int winAmount, string result)
        {
            var currentUser = _securityService.GetCurrentUser(User).Result;
            if (currentUser == null) return Unauthorized();

            var gameHistory = new GameHistory
            {
                UserId = currentUser.Id,
                GameId = gameId,
                BetAmount = betAmount,
                WinAmount = winAmount,
                Result = result ?? string.Empty,
                PlayedAt = DateTime.Now
            };

            _gameHistoryAppService.Add(gameHistory);
            return Ok();
        }

        [Authorize(Roles = nameof(Roles.Admin) + ", " + nameof(Roles.Manager))]
        public IActionResult Delete(int id)
        {
            bool deleted = _gameHistoryAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(GameHistoryController.Select));
            }
            else
                return NotFound();
        }
    }
}
