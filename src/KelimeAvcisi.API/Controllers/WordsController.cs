using KelimeAvcisi.Business.DTOs.Words;
using KelimeAvcisi.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KelimeAvcisi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class WordsController : ControllerBase
{
    private readonly IWordService _wordService;

    public WordsController(IWordService wordService)
    {
        _wordService = wordService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WordDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WordDto>>> GetAll(CancellationToken cancellationToken)
    {
        var words = await _wordService.GetAllAsync(cancellationToken);
        return Ok(words);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WordDto>> Create(
        [FromBody] CreateWordRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _wordService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _wordService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
