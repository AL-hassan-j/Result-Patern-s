namespace Gilgamesh.Results.Configuration;

/// <summary>
/// Provides configuration options that control result creation and error handling behavior.
/// </summary>
public sealed class ResultOptions
{
    /// <summary>
    /// Gets or sets how <see langword="null"/> values are handled when creating a successful result.
    /// Defaults to <see cref="NullValueBehavior.Throw"/>.
    /// </summary>
    public NullValueBehavior NullValue { get; set; } = NullValueBehavior.Throw;

    /// <summary>
    /// Gets or sets the <see cref="DomainError"/> used when a <see langword="null"/> value results in a failure.
    /// Defaults to <see cref="DomainError.NullValue"/>.
    /// </summary>
    public DomainError NullValueError { get; set; } = DomainError.NullValue;
}