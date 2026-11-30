using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.GameLogs;

namespace PRG.EVA01.SeaBattle.Controllers
{
    [Authorize(Roles ="Administrator,Player")]
    public class GameLogsController : Controller
    {
        private readonly SeaBattleDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public GameLogsController(SeaBattleDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: GameLogs
        public async Task<IActionResult> Index(int? gameId)
        {
            var gameLogs = from gl in _context.GameLogs
                           select new GameLogIndexViewModel
                           {
                               Id = gl.Id,
                               GameId = gl.GameId,
                               PlayerName = gl.PlayerName,
                               LocationLetter = gl.LocationLetter,
                               LocationNumber = gl.LocationNumber,
                               Result = gl.Result,
                               CreatedOn = gl.CreatedOn
                           };

            string? userId = _userManager.GetUserId(User);

            if (!User.IsInRole("Administrator"))
            {
                var ownedGameIds = _context.Games
                    .Where(g => g.UserId == userId)
                    .Select(g => g.Id);

                gameLogs = gameLogs.Where(gl => ownedGameIds.Contains(gl.GameId));
            }

            if (gameId == null)
            {
                return View(await gameLogs.ToListAsync());
            }

            return View(await gameLogs.Where(gl => gl.GameId == gameId).ToListAsync());
        }

        // GET: GameLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string? userId = _userManager.GetUserId(User);

            GameLogDetailsViewModel? gameLog;

            if (User.IsInRole("Administrator"))
            {
                gameLog = await _context.GameLogs
                    .Select(gl => new GameLogDetailsViewModel
                    {
                        Id = gl.Id,
                        GameId = gl.GameId,
                        PlayerName = gl.PlayerName,
                        LocationLetter = gl.LocationLetter,
                        LocationNumber = gl.LocationNumber,
                        Result = gl.Result,
                        CreatedOn = gl.CreatedOn
                    })
                    .FirstOrDefaultAsync(gl => gl.Id == id);
            }
            else 
            {
                var ownedGameIds = _context.Games
                    .Where(g => g.UserId == userId)
                    .Select(g => g.Id);

                gameLog = await _context.GameLogs
                    .Where(gl => ownedGameIds.Contains(gl.GameId))
                    .Select(gl => new GameLogDetailsViewModel
                    {
                        Id = gl.Id,
                        GameId = gl.GameId,
                        PlayerName = gl.PlayerName,
                        LocationLetter = gl.LocationLetter,
                        LocationNumber = gl.LocationNumber,
                        Result = gl.Result,
                        CreatedOn = gl.CreatedOn
                    })
                    .FirstOrDefaultAsync(gl => gl.Id == id);
            }

            if (gameLog == null)
            {
                return NotFound();
            }

            return View(gameLog);
        }

        // GET: GameLogs/Delete/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gameLog = await _context.GameLogs
                .Select(gl => new GameLogDeleteViewModel
                {
                    Id = gl.Id,
                    GameId = gl.GameId,
                    PlayerName = gl.PlayerName,
                    LocationLetter = gl.LocationLetter,
                    LocationNumber = gl.LocationNumber,
                    Result = gl.Result,
                    CreatedOn = gl.CreatedOn
                })
                .FirstOrDefaultAsync(gl => gl.Id == id);

            if (gameLog == null)
            {
                return NotFound();
            }

            return View(gameLog);
        }

        // POST: GameLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gameLog = await _context.GameLogs.FindAsync(id);
            if (gameLog != null)
            {
                _context.GameLogs.Remove(gameLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GameLogExists(int id)
        {
            return _context.GameLogs.Any(e => e.Id == id);
        }
    }
}
