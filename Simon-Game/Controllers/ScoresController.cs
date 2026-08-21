using Microsoft.AspNetCore.Mvc;
using Simon_Game.Data;
using Simon_Game.Models;

namespace SimonGameMvc.Controllers;

/// <summary>
/// Leaderboard page + scoring API. The game client POSTs finished results to
/// <see cref="Submit"/>; <see cref="Index"/> renders the ranked board from the
/// same persisted data.
/// </summary>
public class ScoresController : Controller
{
    private readonly IScoreRepository _scoreService;

    public ScoresController(IScoreRepository scoreService) => _scoreService = scoreService;

    // GET /Scores  (aliased as /Leaderboard) -> ranked leaderboard view.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var top = await _scoreService.GetTopScoresAsync(20);
        return View(top);
    }

    // POST /Scores/Submit -> JSON API used by the game client on game over.
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] GameResultDto result)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entry = await _scoreService.SubmitResultAsync(result.PlayerName, result.LevelReached);
        return Ok(new
        {
            id = entry.Id,
            playerName = entry.PlayerName,
            levelReached = entry.LevelReached,
            achievedAt = entry.AchievedAt
        });
    }
}
