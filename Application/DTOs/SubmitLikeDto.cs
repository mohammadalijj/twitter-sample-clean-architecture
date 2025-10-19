namespace Application.DTOs;

public sealed record SubmitLikeDto(Guid articleId);
public sealed record SubmitCommentLikeDto(Guid commentId);
