using System.Security.Claims;
using KelimeAvcisi.Business.DTOs.Game;
using KelimeAvcisi.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KelimeAvcisi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpPost("start")]
    [ProducesResponseType(typeof(GameSessionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<GameSessionDto>> Start(
        [FromBody] StartGameRequestDto? request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var session = await _gameService.StartGameAsync(userId, request ?? new StartGameRequestDto(), cancellationToken);
        return Ok(session);
    }

    [HttpGet("{sessionId:guid}")]
    [ProducesResponseType(typeof(GameSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameSessionDto>> GetSession(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var session = await _gameService.GetSessionAsync(userId, sessionId, cancellationToken);
        return Ok(session);
    }

    [HttpPost("{sessionId:guid}/guess")]
    [ProducesResponseType(typeof(GuessResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuessResultDto>> SubmitGuess(
        Guid sessionId,
        [FromBody] GuessRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _gameService.SubmitGuessAsync(userId, sessionId, request, cancellationToken);
        return Ok(result);
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");
    }
}
