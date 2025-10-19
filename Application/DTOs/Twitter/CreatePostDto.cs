namespace Application.DTOs.Twitter;
public sealed record CreatePostDto(string text, string imageUrl);
public sealed record CreateFollowerDto(Guid destId);
public sealed record DeleteFollowerDto(Guid destId);

