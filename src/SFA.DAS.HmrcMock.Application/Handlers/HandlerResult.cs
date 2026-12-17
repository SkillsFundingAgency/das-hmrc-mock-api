namespace SFA.DAS.HmrcMock.Application.Handlers;

public enum HandlerOutcome
{
    Ok,
    BadRequest,
    NotFound,
    Unavailable,
    InternalError,
    NoContent
}

public sealed record HandlerResult<T>
{
    public HandlerOutcome Outcome { get; private init; }
    public T? Value { get; private init; }

    public object? Error { get; private init; }

    public static HandlerResult<T> Ok(T value) => new() { Outcome = HandlerOutcome.Ok, Value = value };

    public static HandlerResult<T> Fail(HandlerOutcome outcome, object? error = null) => new() { Outcome = outcome, Error = error };
}
