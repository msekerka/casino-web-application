using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Casino.Application.Abstraction;
using Casino.Infrastructure.Identity.Enums;
using Casino.Application.Implementation;

namespace Casino.Areas.Player.Controllers
{
    [Area("Player")]
    [Authorize(Roles = nameof(Roles.Player))]
    public class GetCurrentTokensController : Controller
    {
        IGetTokenService _tokenService;
        ISecurityService _securityService;

        public GetCurrentTokensController(IGetTokenService tokenService, ISecurityService securityService)
        {
            _tokenService = tokenService;
            _securityService = securityService;
        }

        [HttpGet]
        public IActionResult GetCurrent()
        {
            var user = _securityService.GetCurrentUser(User).Result;
            if (user == null)
                return Json(new { tokens = 0 });

            int tokens = _tokenService.GetCurrentTokens(user);
            return Json(new { tokens });
        }

        [HttpPost]
        public IActionResult ApplyGameResult(int amount, int? userId)
        {
            if (userId.HasValue)
            {
                _tokenService.AddTokens(userId.Value, amount);
                return Ok();
            }

            var currentUser = _securityService.GetCurrentUser(User).Result;
            if (currentUser == null)
                return Unauthorized();

            _tokenService.AddTokens(currentUser.Id, amount);
            return Ok();
        }
    }
}
