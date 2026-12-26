[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Result_Pattern_Settings_Tests;

/// <summary>
/// Unit tests for <see cref="ResultSettings"/> and how <see cref="NullValueBehavior"/>
/// affects <see cref="Result{T}.Success(T)"/>.
/// </summary>

[CollectionDefinition("ResultSettings", DisableParallelization = true)]
public class ResultSettingsTests
{
    /// <summary>
    /// Resets global <see cref="ResultSettings"/> state before each test runs
    /// to prevent cross-test state pollution.
    /// </summary>
    public ResultSettingsTests()
    {
        ResultSettings.Reset();
    }

    /// <summary>
    /// Verifies switching across default, <see cref="NullValueBehavior.ConvertToFailure"/>,
    /// and <see cref="NullValueBehavior.Allow"/> modes sequentially when resetting
    /// <see cref="ResultSettings"/> between transitions.
    /// </summary>
    [Fact]
    public void NullValueBehavior_SwitchingBetweenModesWithReset_BehavesAsExpected()
    {
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));

        ResultSettings.Reset();
        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.ConvertToFailure);

        var resultWithConvertToFailure = Result<string>.Success(null!);

        Assert.True(resultWithConvertToFailure.IsFailure);
        Assert.Equal(DomainError.NullValue, resultWithConvertToFailure.Error);

        ResultSettings.Reset();
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));

        ResultSettings.Reset();
        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.Allow);

        var resultWithAllow = Result<string>.Success(null!);

        Assert.True(resultWithAllow.IsSuccess);
        Assert.Null(resultWithAllow.Value);

        ResultSettings.Reset();
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));
    }

    /// <summary>
    /// Verifies that passing <see langword="null"/> to <see cref="Result{T}.Success(T)"/>
    /// throws <see cref="ArgumentNullException"/> under the default configuration.
    /// </summary>
    [Fact]
    public void Success_WithNull_ByDefault_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));
    }

    /// <summary>
    /// Verifies that <see cref="NullValueBehavior.ConvertToFailure"/> produces a failed result
    /// with <see cref="DomainError.NullValue"/> when <see langword="null"/> is passed.
    /// </summary>
    [Fact]
    public void Success_WithNull_ConvertToFailure_ShouldReturnFailure()
    {
        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.ConvertToFailure);

        var result = Result<string>.Success(null!);

        Assert.True(result.IsFailure);
        Assert.Equal(DomainError.NullValue, result.Error);
    }

    /// <summary>
    /// Verifies that <see cref="NullValueBehavior.Allow"/> allows <see langword="null"/> values
    /// and returns a successful result.
    /// </summary>
    [Fact]
    public void Success_WithNull_Allow_ShouldSucceedWithNullValue()
    {
        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.Allow);

        var result = Result<string>.Success(null!);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    /// <summary>
    /// Verifies that calling <see cref="ResultSettings.Configure"/> more than once
    /// throws <see cref="InvalidOperationException"/>.
    /// </summary>
    [Fact]
    public void Configure_CalledTwice_ShouldThrow()
    {
        ResultSettings.Configure(o => { });

        Assert.Throws<InvalidOperationException>(() => ResultSettings.Configure(o => { }));

    }

    /// <summary>
    /// Verifies that passing a <see langword="null"/> nullable value under
    /// <see cref="NullValueBehavior.ConvertToFailure"/> produces a failed result
    /// and throws <see cref="InvalidOperationException"/> when accessing <see cref="Result{T}.Value"/>.
    /// </summary>
    [Fact]
    public void Success_WithNullableIntNull_ConvertToFailure_ReturnsFailureAndThrowsOnValueAccess()
    {

        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.ConvertToFailure);

        var result = Result<int?>.Success(null!);

        Assert.True(result.IsFailure);

        Assert.Throws<InvalidOperationException>(() => result.Value);
    
    }

    [Fact]
    public void Success_WithNullableIntNull_Allow_ReturnsSuccessWithNullValue()
    {
        ResultSettings.Configure(o => o.NullValue = NullValueBehavior.Allow);

        var result = Result<int?>.Success(null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }
}