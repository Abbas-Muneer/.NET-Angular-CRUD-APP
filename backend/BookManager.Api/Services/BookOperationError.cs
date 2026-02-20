namespace BookManager.Api.Services;

public enum BookOperationErrorType
{
    Validation,
    Conflict,
    NotFound
}

public sealed record BookOperationError(BookOperationErrorType Type, string Field, string Message);
