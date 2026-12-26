
namespace Gilgamesh.Results;



/// <summary>
/// Represents the result of an operation that returns a value of type <typeparamref name="T"/>
/// on success, or a <see cref="DomainError"/> on failure.
/// </summary>
/// <typeparam name="T">The type of the value returned on success.</typeparam>
public sealed class Result<T> : ResultBase
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, DomainError error) : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    /// Creates a successful <see cref="Result{T}"/> containing the specified <paramref name="value"/>.
    /// </summary>
    /// <param name="value">The value to wrap in a successful result.</param>
    /// <returns>
    /// A successful result containing <paramref name="value"/>. If <paramref name="value"/> is
    /// <see langword="null"/>, the outcome depends on <see cref="ResultOptions.NullValue"/>:
    /// a failed result for <see cref="NullValueBehavior.ConvertToFailure"/>, or a successful
    /// result holding <see langword="null"/> for <see cref="NullValueBehavior.Allow"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/> and <see cref="NullValueBehavior.Throw"/>
    /// is configured (the default).
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <see cref="ResultOptions.NullValue"/> holds an undefined <see cref="NullValueBehavior"/> value.
    /// </exception>
    /// <remarks>
    /// Null handling is configured once at startup through <see cref="ResultSettings"/>.
    /// </remarks>
    public static Result<T> Success(T value)
    {
        if (value is null)
        {
            var options = ResultSettings.Current;

            return options.NullValue switch
            {
                NullValueBehavior.Throw => throw new ArgumentNullException(nameof(value)),
                NullValueBehavior.ConvertToFailure => Failure(options.NullValueError),
                NullValueBehavior.Allow => new(value, true, DomainError.None),
                _ => throw new ArgumentOutOfRangeException(nameof(options.NullValue), options.NullValue, "Unknown null-value behavior.")
            };
        }

        return new(value, true, DomainError.None);
    }

    /// <summary>
    /// The value produced when the operation succeeds; throws if accessed on a failed result.
    /// </summary>
    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Cannot access Value of a failed result.");

    /// <summary>
    /// Converts a nullable value into a <see cref="Result{T}"/>, returning a failed result
    /// with the specified <paramref name="error"/> if <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    /// <param name="value">The nullable value to convert.</param>
    /// <param name="error">The <see cref="DomainError"/> to return when <paramref name="value"/> is <see langword="null"/>.</param>
    /// <returns>
    /// A failed <see cref="Result{T}"/> containing <paramref name="error"/> if <paramref name="value"/> is <see langword="null"/>;
    /// otherwise, a successful result containing <paramref name="value"/>.
    /// </returns>
    public static Result<T> FromNullable(T? value, DomainError error)  => value is null ? Failure(error) : Success(value);

    /// <summary>
    /// Invokes <paramref name="onSuccess"/> with the value when the operation succeeded,
    /// or <paramref name="onFailure"/> with the error when it failed, and returns the outcome.
    /// </summary>
    /// <typeparam name="TOut">The type returned by both delegates.</typeparam>
    /// <param name="onSuccess">Invoked with the result value on success.</param>
    /// <param name="onFailure">Invoked with the <see cref="DomainError"/> on failure.</param>
    /// <returns>The value returned by whichever delegate was invoked.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.
    /// </exception>
    public TOut Match<TOut>(Func<T, TOut> onSuccess, Func<DomainError, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess(Value) : onFailure(Error);
    }

    /// <summary>
    /// Matches the result state and executes the corresponding action without returning a value.
    /// </summary>
    /// <param name="onSuccess">The action to invoke with the result value when the operation succeeds.</param>
    /// <param name="onFailure">The action to invoke with the <see cref="DomainError"/> when the operation fails.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.
    /// </exception>
    public void Match(Action<T> onSuccess, Action<DomainError> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        if (IsSuccess)
            onSuccess(_value!);
        else
            onFailure(Error);
    }

    /// <summary>
    /// Creates a failed result containing the specified error.
    /// </summary>
    public static Result<T> Failure(DomainError error) => new(default, false, error);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> containing a validation <see cref="DomainError"/>
    /// populated with field-specific error messages.
    /// </summary>
    /// <param name="errors">A dictionary mapping field or property names to their validation error messages.</param>
    /// <param name="code">The error code identifying the validation failure.</param>
    /// <param name="message">The human-readable summary message describing the validation failure.</param>
    /// <returns>
    /// A failed <see cref="Result{T}"/> wrapping a <see cref="DomainError"/> of kind <see cref="ErrorKind.Validation"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="errors"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="errors"/> is empty.</exception>
    public static Result<T> Failure(
        IDictionary<string, string[]> errors,
        string code = "General.Validation",
        string message = "One or more validation errors occurred.")
        => Failure(DomainError.Validation(errors, code, message));


    /// <summary>
    /// Implicitly converts a value into a successful <see cref="Result{T}"/> by calling
    /// <see cref="Success(T)"/>.
    /// </summary>
    /// <remarks>
    /// A <see langword="null"/> value follows the configured <see cref="NullValueBehavior"/>,
    /// so with the default setting the conversion throws <see cref="ArgumentNullException"/>.
    /// </remarks>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>
    /// Implicitly converts a <see cref="DomainError"/> into a failed <see cref="Result{T}"/>.
    /// </summary>
    public static implicit operator Result<T>(DomainError error) => Failure(error);


}
