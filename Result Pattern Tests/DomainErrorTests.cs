namespace Result_Pattern_Tests;

using Gilgamesh.Results;
using Gilgamesh.Results.Errors;

public class DomainErrorTests
{
    /// <summary>
    /// Verifies that the numeric values of <see cref="ErrorKind"/> never change (public API contract).
    /// </summary>
    [Theory]
    [InlineData(ErrorKind.None, 0)]
    [InlineData(ErrorKind.Failure, 1)]
    [InlineData(ErrorKind.Validation, 2)]
    [InlineData(ErrorKind.NotFound, 3)]
    [InlineData(ErrorKind.Conflict, 4)]
    [InlineData(ErrorKind.Unauthorized, 5)]
    [InlineData(ErrorKind.Forbidden, 6)]
    [InlineData(ErrorKind.Unavailable, 7)]
    [InlineData(ErrorKind.TooManyRequests, 8)]
    [InlineData(ErrorKind.Timeout, 9)]
    [InlineData(ErrorKind.PayloadTooLarge, 10)]
    [InlineData(ErrorKind.UnsupportedMediaType, 11)]
    [InlineData(ErrorKind.BusinessRule, 12)]
    public void ErrorKind_NumericValue_ShouldStayStable(ErrorKind kind, int expected)
    {
        Assert.Equal(expected, (int)kind);
    }

    /// <summary>
    /// Verifies that every factory method sets the matching kind, code and message.
    /// </summary>
    [Theory]
    [InlineData(ErrorKind.Failure)]
    [InlineData(ErrorKind.Validation)]
    [InlineData(ErrorKind.NotFound)]
    [InlineData(ErrorKind.Conflict)]
    [InlineData(ErrorKind.Unauthorized)]
    [InlineData(ErrorKind.Forbidden)]
    [InlineData(ErrorKind.Unavailable)]
    [InlineData(ErrorKind.TooManyRequests)]
    [InlineData(ErrorKind.Timeout)]
    [InlineData(ErrorKind.PayloadTooLarge)]
    [InlineData(ErrorKind.UnsupportedMediaType)]
    [InlineData(ErrorKind.BusinessRule)]
    public void Factory_ForEachKind_ShouldSetKindCodeAndMessage(ErrorKind kind)
    {
        Func<string, string, DomainError> factory = kind switch
        {
            ErrorKind.Failure => DomainError.Failure,
            ErrorKind.Validation => DomainError.Validation,
            ErrorKind.NotFound => DomainError.NotFound,
            ErrorKind.Conflict => DomainError.Conflict,
            ErrorKind.Unauthorized => DomainError.Unauthorized,
            ErrorKind.Forbidden => DomainError.Forbidden,
            ErrorKind.Unavailable => DomainError.Unavailable,
            ErrorKind.TooManyRequests => DomainError.TooManyRequests,
            ErrorKind.Timeout => DomainError.Timeout,
            ErrorKind.PayloadTooLarge => DomainError.PayloadTooLarge,
            ErrorKind.UnsupportedMediaType => DomainError.UnsupportedMediaType,
            ErrorKind.BusinessRule => DomainError.BusinessRule,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        var error = factory("Test.Code", "Test message");

        Assert.Equal(kind, error.Kind);
        Assert.Equal("Test.Code", error.Code);
        Assert.Equal("Test message", error.Message);
        Assert.True(error.Is(kind));
        Assert.False(error.IsNone());
    }

    /// <summary>
    /// Verifies that both validation entry points use the same default error code.
    /// </summary>
    [Fact]
    public void ValidationDictionary_DefaultCode_ShouldBeGeneralValidation()
    {
        var errors = new Dictionary<string, string[]> { ["Email"] = ["Required"] };

        Assert.Equal("General.Validation", DomainError.Validation(errors).Code);
        Assert.Equal("General.Validation", Result<string>.Failure(errors).Error.Code);
    }

    /// <summary>
    /// Verifies that a failed result cannot be created with <see cref="DomainError.None"/>.
    /// </summary>
    [Fact]
    public void Failure_WithNoneError_ShouldThrowInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Result.Failure(DomainError.None));
        Assert.Throws<InvalidOperationException>(() => Result<int>.Failure(DomainError.None));
    }

    /// <summary>
    /// Verifies that the non-generic Match invokes only the branch that fits the result state.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Match_NonGeneric_ShouldInvokeTheCorrectBranch(bool success)
    {
        var result = success ? Result.Success() : Result.Failure(DomainError.NullValue);

        Assert.Equal(success, result.Match(() => true, _ => false));
    }
}
