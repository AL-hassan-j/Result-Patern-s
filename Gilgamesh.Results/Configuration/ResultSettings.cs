namespace Gilgamesh.Results.Configuration;

/// <summary>
/// Provides global configuration for result creation and error handling behavior.
/// </summary>
public static class ResultSettings
{
    private static readonly object Gate = new();
    private static ResultOptions _current = new();
    private static bool _locked;

    /// <summary>
    /// Gets the active <see cref="ResultOptions"/> instance and locks further configuration changes.
    /// </summary>
    internal static ResultOptions Current
    {
        get { lock (Gate) { _locked = true; return _current; } }
    }

    /// <summary>
    /// Configures global <see cref="ResultOptions"/> once during application startup before any result is created.
    /// </summary>
    /// <param name="configure">A delegate used to modify a new <see cref="ResultOptions"/> instance.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configure"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when settings have already been locked or configured.
    /// </exception>
    public static void Configure(Action<ResultOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        lock (Gate)
        {
            if (_locked)
                throw new InvalidOperationException(
                    "Result settings must be configured once, at startup, before any Result is created.");

            var options = new ResultOptions();
            configure(options);
            _current = options;
            _locked = true;
        }
    }

    /// <summary>
    /// Resets the configuration to default values and unlocks it for subsequent configuration.
    /// </summary>
    internal static void Reset()
    {
        lock (Gate)
        {
            _current = new ResultOptions();
            _locked = false;
        }
    }
}