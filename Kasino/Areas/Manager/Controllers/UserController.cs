using Casino.Application.Abstraction;
using Casino.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Casino.Infrastructure.Identity.Enums;
using Casino.Infrastructure.Identity;

namespace Casino.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles = nameof(Roles.Manager))]
    public class UserController : Controller
    {
        IUserAppService _userAppService;

        public UserController(IUserAppService userAppService)
        {
            _userAppService = userAppService;
        }

        public IActionResult Select()
        {
            IList<User> users = _userAppService.Select();
            return View(users);
        }

        public IActionResult Delete(int id)
        {
            bool deleted = _userAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(UserController.Select));
            }
            else
                return NotFound();
        }
    }
}
