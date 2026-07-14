using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Casino.Infrastructure.Identity.Enums;

namespace Casino.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class TokenController : Controller
    {
        ITokenAppService _tokenAppService;

        public TokenController(ITokenAppService tokenAppService)
        {
            _tokenAppService = tokenAppService;
        }

        public IActionResult Select()
        {
            IList<Token> tokens = _tokenAppService.Select();
            return View(tokens);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Token token)
        {
            if (ModelState.IsValid)
            {
                _tokenAppService.Add(token);

                return RedirectToAction(nameof(TokenController.Select));
            }

            return View(token);
        }

        public IActionResult Delete(int id)
        {
            bool deleted = _tokenAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(TokenController.Select));
            }
            else
                return NotFound();
        }
    }
}
