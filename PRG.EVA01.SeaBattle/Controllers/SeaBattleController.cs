using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.SeaBattle;

namespace PRG.EVA01.SeaBattle.Controllers
{
    [Authorize(Roles ="Administrator,Player")]
    public class SeaBattleController : Controller
    {
        private readonly ISeaBattleService _seaBattleService;
        private readonly UserManager<IdentityUser> _userManager;

        public SeaBattleController(ISeaBattleService seaBattleService, UserManager<IdentityUser> userManager)
        {
            _seaBattleService = seaBattleService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> ThrowBomb(int gameId)
        {
            string? userId = _userManager.GetUserId(User);
            bool isAdmin = User.IsInRole("Administrator");

            var viewModel = await _seaBattleService.GetThrowBombViewModelAsync(gameId, userId, isAdmin);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThrowBomb(ThrowBombViewModel throwBombViewModel)
        {
            string? userId = _userManager.GetUserId(User);
            bool isAdmin = User.IsInRole("Administrator");

            var viewModel = await _seaBattleService.ThrowBombAsync(throwBombViewModel, userId, isAdmin);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
