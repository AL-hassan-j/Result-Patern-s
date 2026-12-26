namespace Gilgamesh.Results.Configuration;

/// <summary>
/// Specifies how a <see langword="null"/> value is handled when creating a successful result.
/// </summary>
public enum NullValueBehavior
{
    /// <summary>
    /// Throws an exception when a <see langword="null"/> value is passed.
    /// </summary>
    Throw = 0,

    /// <summary>
    /// Converts the operation into a failed result instead of succeeding with a <see langword="null"/> value.
    /// </summary>
    ConvertToFailure = 1,

    /// <summary>
    /// Allows a <see langword="null"/> value and treats the result as successful.
    /// </summary>
    Allow = 2
}