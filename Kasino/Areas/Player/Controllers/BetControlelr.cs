using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Casino.Infrastructure.Identity.Enums;

namespace Casino.Areas.Player.Controllers
{
    [Area("Player")]
    [Authorize(Roles = nameof(Roles.Player))]
    public class BetController : Controller
    {
        IBetAppService _betService;
        ISecurityService _securityService;

        public BetController(IBetAppService betService, ISecurityService securityService)
        {
            _betService = betService;
            _securityService = securityService;
        }

        [HttpPost]
        public IActionResult Save(int gameId, int amount, int potentialWin, string status = "Pending")
        {
            var currentUser = _securityService.GetCurrentUser(User).Result;
            if (currentUser == null) return Unauthorized();

            var bet = new Bet
            {
                UserId = currentUser.Id,
                GameId = gameId,
                Amount = amount,
                PotentialWin = potentialWin,
                Status = status
            };

            _betService.Save(bet);
            return Ok();
        }
    }
}
