namespace Gilgamesh.Results;

/// <summary>
/// Represents the result of an operation that does not return a value,
/// succeeding or failing with a <see cref="DomainError"/>.
/// </summary>
public sealed class Result : ResultBase
{
    /// <param name="isSuccess"> Indicates whether the operation succeeded or failed.</param>
    /// <param name="error"> The error associated with the result, or <see cref="DomainError.None"/> on success.</param>
    private Result(bool isSuccess, DomainError error) : base(isSuccess, error) {}
    /// <summary>
    /// Creates a successful result with no return value.
    /// </summary>
    public static Result Success() => new(true, DomainError.None);

    /// <summary>
    /// Creates a failed result containing the specified error.
    /// </summary>
    public static Result Failure(DomainError error) => new(false, error);

    /// <summary>
    /// Implicitly converts a <see cref="DomainError"/> into a failed <see cref="Result"/>.
    /// </summary>
    public static implicit operator Result(DomainError error) => Failure(error);

    /// <summary>
    /// Matches the result state and executes the corresponding function to produce a value of type <typeparamref name="TOut"/>.
    /// </summary>
    /// <typeparam name="TOut">The type of the value returned by both <paramref name="onSuccess"/> and <paramref name="onFailure"/>.</typeparam>
    /// <param name="onSuccess">The function to invoke when the operation succeeds.</param>
    /// <param name="onFailure">The function to invoke with the <see cref="DomainError"/> when the operation fails.</param>
    /// <returns>
    /// The result of <paramref name="onSuccess"/> if <see cref="ResultBase.IsSuccess"/> is <see langword="true"/>;
    /// otherwise, the result of <paramref name="onFailure"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.
    /// </exception>
    public TOut Match<TOut>(Func<TOut> onSuccess, Func<DomainError, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess() : onFailure(Error);
    }

    /// <summary>
    /// Matches the result state and executes the corresponding action without returning a value.
    /// </summary>
    /// <param name="onSuccess">The action to invoke when the operation succeeds.</param>
    /// <param name="onFailure">The action to invoke with the <see cref="DomainError"/> when the operation fails.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.
    /// </exception>
    public void Match(Action onSuccess, Action<DomainError> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        if (IsSuccess)
            onSuccess();
        else
            onFailure(Error);
    }


}