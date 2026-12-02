 
namespace Result_Pattern_Tests;

public sealed class ResultMatchTests
{

    [Fact]
    public void Match_Generic_WhenSuccess_InvokesOnSuccessAndReturnsTransformedValue()
    {
        // Arrange
        var result = Result<int>.Success(42);
        var failureCalled = false;

        // Act
        var output = result.Match(
            onSuccess: val => $"Value: {val}",
            onFailure: _ =>
            {
                failureCalled = true;
                return "Failed";
            });

        // Assert
        Assert.Equal("Value: 42", output);
        Assert.False(failureCalled);
    }

    [Fact]
    public void Match_Generic_WhenFailure_InvokesOnFailureAndReturnsErrorValue()
    {
        // Arrange
        var expectedError = new DomainError("ERR_01", "Something went wrong", ErrorKind.Failure);
        var result = Result<int>.Failure(expectedError);
        var successCalled = false;

        // Act
        var output = result.Match(
            onSuccess: _ =>
            {
                successCalled = true;
                return "Succeeded";
            },
            onFailure: err => $"Error: {err.Code}");

        // Assert
        Assert.Equal("Error: ERR_01", output);
        Assert.False(successCalled);
    }

    [Fact]
    public void Match_Generic_WhenOnSuccessIsNull_ThrowsArgumentNullException()
    {
        var result = Result<int>.Success(10);

        Assert.Throws<ArgumentNullException>(() =>
            result.Match(null!, _ => "fallback"));
    }

    [Fact]
    public void Match_Generic_WhenOnFailureIsNull_ThrowsArgumentNullException()
    {
        var result = Result<int>.Success(10);

        Assert.Throws<ArgumentNullException>(() =>
            result.Match(val => val.ToString(), null!));
    }

    [Fact]
    public void Match_GenericVoid_WhenSuccess_ExecutesOnSuccessOnly()
    {
        // Arrange
        var result = Result<string>.Success("Hassan");
        string? capturedValue = null;
        var failureCalled = false;

        // Act
        result.Match(
            onSuccess: val => capturedValue = val,
            onFailure: _ => failureCalled = true);

        // Assert
        Assert.Equal("Hassan", capturedValue);
        Assert.False(failureCalled);
    }

    [Fact]
    public void Match_GenericVoid_WhenFailure_ExecutesOnFailureOnly()
    {
        // Arrange
        var expectedError = new DomainError("NOT_FOUND", "User not found", ErrorKind.NotFound);
        var result = Result<string>.Failure(expectedError);
        DomainError? capturedError = null;
        var successCalled = false;

        // Act
        result.Match(
            onSuccess: _ => successCalled = true,
            onFailure: err => capturedError = err);

        // Assert
        Assert.Equal(expectedError, capturedError);
        Assert.False(successCalled);
    }

    [Fact]
    public void Match_GenericVoid_WhenDelegatesAreNull_ThrowsArgumentNullException()
    {
        var result = Result<string>.Success("test");

        Assert.Throws<ArgumentNullException>(() => result.Match(null!, _ => { }));
        Assert.Throws<ArgumentNullException>(() => result.Match(_ => { }, null!));
    }


    [Fact]
    public void Match_NonGeneric_WhenSuccess_InvokesOnSuccess()
    {
        // Arrange
        var result = Result.Success();
        var failureCalled = false;

        // Act
        var output = result.Match(
            onSuccess: () => "OK",
            onFailure: _ =>
            {
                failureCalled = true;
                return "FAIL";
            });

        // Assert
        Assert.Equal("OK", output);
        Assert.False(failureCalled);
    }

    [Fact]
    public void Match_NonGeneric_WhenFailure_InvokesOnFailure()
    {
        // Arrange
        var expectedError = new DomainError("CONFLICT", "Duplicate entry", ErrorKind.Conflict);
        var result = Result.Failure(expectedError);
        var successCalled = false;

        // Act
        var output = result.Match(
            onSuccess: () =>
            {
                successCalled = true;
                return "OK";
            },
            onFailure: err => err.Code);

        // Assert
        Assert.Equal("CONFLICT", output);
        Assert.False(successCalled);
    }

    [Fact]
    public void Match_NonGenericVoid_WhenSuccessAndFailure_ExecutesExpectedAction()
    {
        // Arrange
        var successResult = Result.Success();
        var error = new DomainError("ERR", "Failed", ErrorKind.Failure);
        var failureResult = Result.Failure(error);

        var successRan = false;
        DomainError? capturedError = null;

        // Act
        successResult.Match(
            onSuccess: () => successRan = true,
            onFailure: _ => { });

        failureResult.Match(
            onSuccess: () => { },
            onFailure: err => capturedError = err);

        // Assert
        Assert.True(successRan);
        Assert.Equal(error, capturedError);
    }

    [Fact]
    public void Match_NonGeneric_WhenDelegatesAreNull_ThrowsArgumentNullException()
    {
        var result = Result.Success();

        Assert.Throws<ArgumentNullException>(() => result.Match<int>(null!, _ => 0));
        Assert.Throws<ArgumentNullException>(() => result.Match(() => 1, null!));
        Assert.Throws<ArgumentNullException>(() => result.Match((Action)null!, _ => { }));
        Assert.Throws<ArgumentNullException>(() => result.Match(() => { }, null!));
    }
}
