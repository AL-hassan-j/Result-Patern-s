namespace Result_Pattern_Tests;

using Gilgamesh.Results.Errors;
using Gilgamesh.Results;

[Collection("ResultTTests")]
public class ResultTTests
{
    /// <summary>
    /// Verifies that creating a successful result with a valid value returns a success state, the expected value, and no error.
    /// </summary>
    [Fact]
    public void Success_WithValidValue_ShouldReturnSuccessWithExpectedValueAndNoError()
    {
        int Num = 10;

        var result = Result<int>.Success(Num);

        Assert.True(result.IsSuccess);

        Assert.False(result.IsFailure);

        Assert.Equal(result.Value, Num);

        Assert.True(result.Error.IsNone());
    }
    /// <summary>
    /// Verifies that creating a failed result with an error returns a failure state, the matching error, and throws when accessing the value.
    /// </summary>
    [Fact]
    public void Failure_WithError_ShoukdReturnFailureWithExpectedErrorAndThrowOnValueAccess()
    {

        var error = DomainError.NotFound("user-not-found", "user Not Found");

        var result = Result<int>.Failure(error);

        Assert.True(result.IsFailure);

        Assert.False(result.IsSuccess);

        Assert.Equal(error, result.Error);

        Assert.Throws<InvalidOperationException>(() => result.Value);

        Assert.False(result.Error.IsNone());


    }
    /// <summary>
    /// Verifies that implicitly converting a valid value to <see cref="Result{T}"/> creates a successful result with the expected value and no error.
    /// </summary>
    [Fact]
    public void ImplicitOperator_WithValidValue_ShouldReturnSuccessWithExpectedValueAndNoError()
    {

        string message = "More C# & Clean Architecture tips on Instagram: @al_hassan.j";

        Result<string> result = message;

        Assert.True(result.IsSuccess);

        Assert.False(result.IsFailure);

        Assert.Equal(message, result.Value);

        Assert.True(result.Error.IsNone());

    }
    /// <summary>
    /// Tests division using <see cref="Result{T}"/> to verify success for valid division and failure when dividing by zero.
    /// </summary>
    [Theory]
    [InlineData(10, 2, 5, true)]
    [InlineData(10, 0, 0, false)]
    public void Divid_WithInputs_ShouldReturnExpectedResultStateAndValue(int a, int b, int expectedValue, bool expectedSuccess)
    {
        var result = Divid(a, b);

        Assert.Equal(expectedSuccess, result.IsSuccess);

        if (expectedSuccess)
        {
            Assert.Equal(expectedValue, result.Value);

        }
        else
        {
            Assert.True(result.IsFailure);
            Assert.Throws<InvalidOperationException>(() => result.Value);
        }


    }

    /// <summary>
    /// Divides two integers and returns a successful result or a domain error when dividing by zero.
    /// </summary>
    private static Result<int> Divid(int a, int b)
    {
        if (b == 0)
        {
            return new DomainError("Math.DivideByZero", "Division by zero is not possible.", ErrorKind.Failure);
        }

        return a / b;
    }

    /// <summary>
    /// Verifies that implicitly converting a <see cref="DomainError"/> to <see cref="Result{T}"/> creates a failed result containing the specified error.
    /// </summary>
    [Fact]
    public void ImplicitOperator_WithDomainError_ShouldReturnFailureWithExpectedError()
    {
        var error = DomainError.Validation("invalid-email", "Invalid email");

        Result<string> result = error;

        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }


    /// <summary>
    /// Verifies that <see cref="Result{T}.FromNullable(T?, DomainError)"/> returns a successful result
    /// containing the original value and <see cref="DomainError.None"/> when a non-null value is provided.
    /// </summary>
    [Fact]
    public void FromNullable_WithNonNullValueAndCustomError_ReturnsSuccess()
    {
        // Arrange
        const int num = 12;

        // Act
        var result = Result<int>.FromNullable(num, DomainError.NullValue);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(num, result.Value);
        Assert.Equal(DomainError.None, result.Error);
    }

    /// <summary>
    /// Verifies that <see cref="Result{T}.FromNullable(T?, DomainError)"/> returns a failed result
    /// carrying the specified <see cref="DomainError"/> when the input value is <c>null</c>.
    /// </summary>
    [Fact]
    public void FromNullable_WithNullValueAndCustomError_ReturnsFailureWithCustomError()
    {
        // Arrange
        int? num = null;
        var error = new DomainError("Item.NotFound", "Item was not found.", ErrorKind.NotFound);

        // Act
        var result = Result<int?>.FromNullable(num, error);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    /// <summary>
    /// Verifies that passing a <see langword="null"/> reference to <see cref="Result{T}.FromNullable"/>
    /// produces a failed result containing the specified <see cref="DomainError"/>.
    /// </summary>
    [Fact]
    public void FromNullable_WithNullReference_ReturnsFailureWithCustomError()
    {
        string? name = null;
        var error = DomainError.NotFound("User.NotFound", "User not found.");

        var result = Result<string>.FromNullable(name, error);

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    /// <summary>
    /// Verifies that <see cref="Result{T}.FromNullable"/> bypasses global null-handling settings
    /// and always returns the explicitly provided <see cref="DomainError"/> when the value is <see langword="null"/>.
    /// </summary>
    [Fact]
    public void FromNullable_WithNull_IgnoresNullValueSettingAndReturnsGivenError()
    {
        var error = DomainError.NotFound("User.NotFound", "User not found.");

        var result = Result<string>.FromNullable(null, error);

        Assert.Equal(error, result.Error);
    }

    /// <summary>
    /// Verifies that <see cref="Result{T}.Failure(IDictionary{string, string[]}, string, string)"/>
    /// returns a failed validation result populated with field-specific error messages
    /// and throws when accessing <see cref="Result{T}.Value"/>.
    /// </summary>
    [Fact]
    public void Failure_WithDictionaryErrors_ShouldReturnValidationFailureWithErrors()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
        {
            ["Email"] = ["البريد الإلكتروني غير صالح."],
            ["Password"] = ["كلمة المرور قصيرة.", "يجب أن تحتوي على رمز."]
        };

        // Act
        var result = Result<string>.Failure(errors);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
        Assert.Equal(ErrorKind.Validation, result.Error.Kind);
        Assert.NotNull(result.Error.Errors);
        Assert.Equal(2, result.Error.Errors.Count);
        Assert.Contains("البريد الإلكتروني غير صالح.", result.Error.Errors["Email"]);
        Assert.Equal(2, result.Error.Errors["Password"].Length);
    }

    /// <summary>
    /// Verifies that passing an empty dictionary to <see cref="Result{T}.Failure(IDictionary{string, string[]}, string, string)"/>
    /// throws an <see cref="ArgumentException"/>.
    /// </summary>
    [Fact]
    public void Failure_WithEmptyDictionary_ShouldThrowArgumentException()
    {
        // Arrange
        var emptyErrors = new Dictionary<string, string[]>();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Result<string>.Failure(emptyErrors));
    }

    /// <summary>
    /// Verifies that passing a <see langword="null"/> dictionary to <see cref="Result{T}.Failure(IDictionary{string, string[]}, string, string)"/>
    /// throws an <see cref="ArgumentNullException"/>.
    /// </summary>
    [Fact]
    public void Failure_WithNullDictionary_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Result<string>.Failure((IDictionary<string, string[]>)null!));
    }

    /// <summary>
    /// Verifies that <see cref="Result{T}.Match{TOut}(Func{T, TOut}, Func{DomainError, TOut})"/>
    /// invokes the failure callback with access to <see cref="DomainError.Errors"/> when validation errors exist.
    /// </summary>
    [Fact]
    public void Match_WhenFailedWithValidationErrors_ShouldInvokeOnFailureWithErrors()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
        {
            ["FullName"] = ["الاسم الكامل مطلوب."]
        };
        var result = Result<int>.Failure(errors);

        // Act
        var errorCount = result.Match(
            onSuccess: _ => 0,
            onFailure: error => error.Errors?.Count ?? 0
        );

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(1, errorCount);
    }
}

