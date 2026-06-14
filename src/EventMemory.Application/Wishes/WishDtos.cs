using EventMemory.Domain.Entities;

namespace EventMemory.Application.Wishes;

public sealed record CreateWishRequest(string? GuestName, string Message);

public sealed record GuestWishResponse(Guid Id, string? GuestName, string Message, DateTimeOffset CreatedAt)
{
    public static GuestWishResponse FromEntity(GuestWish wish) =>
        new(wish.Id, wish.GuestName, wish.Message, wish.CreatedAt);
}
