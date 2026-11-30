
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;

[Authorize (Roles ="Administrator,Player")]
public class GamesController : Controller
{
    private readonly SeaBattleDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public GamesController(SeaBattleDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: GAMES
    public async Task<IActionResult> Index()    
    {
        string? userId = _userManager.GetUserId(User);

        if (!User.IsInRole("Administrator"))
        {
            return View(await _context.Games.Where(g => g.UserId == userId).ToListAsync());
        }

        return View(await _context.Games.ToListAsync());
    }

    // GET: GAMES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        string? userId = _userManager.GetUserId(User);

        Game? game;

        if (User.IsInRole("Administrator"))
        {
            game = await _context.Games
                .Include(g => g.Boats)
                .ThenInclude(b => b.Location)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
        else
        {
            game = await _context.Games
                .Include(g => g.Boats)
                .ThenInclude(b => b.Location)
                .FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
        }

        if (game == null)
        {
            return NotFound();
        }

        return View(game);
    }

    // GET: GAMES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GAMES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PlayerName")] Game game)
    {
        if (ModelState.IsValid)
        {
            string? userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized();
            }

            game.UserId = userId;
            game.Boats = await LoadBoats();

            _context.Add(game);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(game);
    }

    // GET: GAMES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        string? userId = _userManager.GetUserId(User);

        Game? game;

        if (User.IsInRole("Administrator"))
        {
            game = await _context.Games.FindAsync(id);
        }
        else
        {
            game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
        }

        if (game == null)
        {
            return NotFound();
        }

        return View(game);
    }

    // POST: GAMES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,PlayerName,StartedPlayingOn,Status,NumberOfShotsFired,NumberOfShotsHit")] Game game)
    {
        if (id == null || id != game.Id)
        {
            return NotFound();
        }

        string? userId = _userManager.GetUserId(User);

        Game? gameToUpdate;

        if (User.IsInRole("Administrator"))
        {
            gameToUpdate = await _context.Games.FindAsync(game.Id);
        }
        else
        {
            gameToUpdate = await _context.Games.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
        }

        if (gameToUpdate == null)
        {  
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                gameToUpdate.PlayerName = game.PlayerName;

                if (User.IsInRole("Administrator"))
                {
                    gameToUpdate.StartedPlayingOn = game.StartedPlayingOn;
                    gameToUpdate.Status = game.Status;
                    gameToUpdate.NumberOfShotsFired = game.NumberOfShotsFired;
                    gameToUpdate.NumberOfShotsHit = game.NumberOfShotsHit;
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GameExists(game.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(gameToUpdate);
    }

    // GET: GAMES/Delete/5
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var game = await _context.Games
            .FirstOrDefaultAsync(m => m.Id == id);
        if (game == null)
        {
            return NotFound();
        }

        return View(game);
    }

    // POST: GAMES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var game = await _context.Games.FindAsync(id);
        if (game != null)
        {
            _context.Games.Remove(game);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GameExists(int? id)
    {
        return _context.Games.Any(e => e.Id == id);
    }

    private async Task<ICollection<Boat>> LoadBoats()
    {
        ICollection<Boat> boats = new List<Boat>();

        HttpClient client = new();
        client.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net/");

        while (boats.Count < 3)
        {
            HttpResponseMessage message = await client.GetAsync("randomlocation/get/6");

            if (message.IsSuccessStatusCode)
            {
                Location? location = await message.Content.ReadFromJsonAsync<Location>();

                if (location != null)
                {
                    AddBoat(boats, location);
                }
            }
        }

        return boats;
    }

    private bool AddBoat(ICollection<Boat> boats, Location location)
    {
        foreach (Boat boat in boats)
        {
            if (boat.Location != null &&
                boat.Location.Letter == location.Letter &&
                boat.Location.Number == location.Number)
            {
                return false;
            }
        }

        boats.Add(new Boat
        {
            Location = new Location
            {
                Letter = location.Letter,
                Number = location.Number
            },
            Status = BoatStatus.Active
        });

        return true;
    }
}
