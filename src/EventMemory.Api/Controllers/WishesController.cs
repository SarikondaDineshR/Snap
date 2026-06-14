using EventMemory.Application.Wishes;
using Microsoft.AspNetCore.Mvc;

namespace EventMemory.Api.Controllers;

[ApiController]
[Route("api/events/{slug}/wishes")]
public sealed class WishesController : ControllerBase
{
    private readonly WishService _wishes;

    public WishesController(WishService wishes)
    {
        _wishes = wishes;
    }

    [HttpPost]
    public async Task<ActionResult<GuestWishResponse>> Create(string slug, CreateWishRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _wishes.CreateAsync(slug, request, cancellationToken);
            return CreatedAtAction(nameof(List), new { slug }, result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GuestWishResponse>>> List(string slug, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _wishes.ListAsync(slug, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
