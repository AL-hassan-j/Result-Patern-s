# Gilgamesh.Results
 
Gilgamesh.Results is a lightweight .NET library that represents operation outcomes with `Result` and `Result<T>` instead of using exceptions for expected domain failures.
 
The library targets `.NET 10.0`, has no external runtime dependencies, and includes support for categorized domain errors, null-value policies, value transformation through `Match`, and explicit state invariants.
 
## Installation
 
Add a project reference until the package is published:
 
```xml
<ProjectReference Include="path\to\Gilgamesh.Results.csproj" />
```
 
## Namespaces
 
```csharp
using Gilgamesh.Results;
using Gilgamesh.Results.Errors;
using Gilgamesh.Results.Configuration;
```
 
The core types are declared in `Gilgamesh.Results`; `DomainError` and `ErrorKind` are in `Gilgamesh.Results.Errors`, and the null-value configuration types are in `Gilgamesh.Results.Configuration`.
 
## Core API
 
| Type | Purpose |
|---|---|
| `ResultBase` | Base state shared by all results |
| `Result` | Outcome without a return value |
| `Result<T>` | Outcome with a value of type `T` |
| `DomainError` | Immutable, categorized operation error |
| `ErrorKind` | General error category |
| `ResultSettings` | Global startup-time null-value configuration |
| `ResultOptions` | Configuration values used by `ResultSettings` |
| `NullValueBehavior` | Policy for `null` values passed to `Success(T)` |
 
## Result State
 
Every result exposes:
 
```csharp
bool IsSuccess { get; }
bool IsFailure { get; }
DomainError Error { get; }
```
 
Successful results contain `DomainError.None`. Failed results must contain a real error. These invariants are enforced by `ResultBase`.
 
## Results Without a Value
 
Use `Result` for operations such as delete, save, or send:
 
```csharp
public Result DeleteUser(Guid id)
{
    if (id == Guid.Empty)
        return DomainError.Validation(
            "Users.InvalidId",
            "The user ID is invalid.");
 
    // Delete the user...
    return Result.Success();
}
```
 
Create results explicitly:
 
```csharp
Result success = Result.Success();
Result failure = Result.Failure(
    DomainError.NotFound("Users.NotFound", "The user was not found."));
```
 
A `DomainError` can also be converted implicitly to a failed `Result`.
 
## Results With a Value
 
Use `Result<T>` when success produces a value:
 
```csharp
public Result<User> GetUser(Guid id)
{
    if (id == Guid.Empty)
        return DomainError.Validation("Users.InvalidId", "The user ID is invalid.");
 
    User? user = FindUser(id);
 
    return Result<User>.FromNullable(
        user,
        DomainError.NotFound("Users.NotFound", "The user was not found."));
}
```
 
Create values and failures explicitly:
 
```csharp
var success = Result<int>.Success(42);
var failure = Result<User>.Failure(
    DomainError.Unavailable("Users.ServiceUnavailable", "The user service is unavailable."));
```
 
Valid values can also use implicit conversion:
 
```csharp
Result<string> result = "Operation completed";
 
string value = result.Value;
```
 
Access `Value` only after checking success:
 
```csharp
if (result.IsFailure)
{
    Console.WriteLine(result.Error.Message);
}
else
{
    Console.WriteLine(result.Value);
}
```
 
Reading `Value` from a failed result throws `InvalidOperationException`.
 
### FromNullable
 
`FromNullable` is useful when a lookup already returns `null` and you want to supply a specific failure:
 
```csharp
Result<User> result = Result<User>.FromNullable(
    user,
    DomainError.NotFound("Users.NotFound", "The user was not found."));
```
 
Unlike `Success(T)`, `FromNullable(T?, DomainError)` always uses the explicitly supplied error for a null value and does not consult the global null-value setting.
 
## Match
 
`Match` transforms either result state into an output value or executes an action:
 
```csharp
string message = result.Match(
    onSuccess: value => $"Found: {value}",
    onFailure: error => error.Message);
```
 
For a result without a value:
 
```csharp
int statusCode = deleteResult.Match(
    onSuccess: () => 204,
    onFailure: error => error.Kind switch
    {
        ErrorKind.NotFound => 404,
        ErrorKind.Validation => 400,
        ErrorKind.Conflict => 409,
        ErrorKind.Unauthorized => 401,
        ErrorKind.Forbidden => 403,
        ErrorKind.PayloadTooLarge => 413,
        ErrorKind.UnsupportedMediaType => 415,
        ErrorKind.BusinessRule => 422,
        ErrorKind.TooManyRequests => 429,
        ErrorKind.Unavailable => 503,
        ErrorKind.Timeout => 504,
        _ => 500
    });
```
 
Void overloads are also available:
 
```csharp
result.Match(
    onSuccess: value => Console.WriteLine(value),
    onFailure: error => Console.WriteLine(error.Message));
```
 
Both delegates are validated and cannot be `null`.
 
## DomainError
 
`DomainError` is an immutable record:
 
```csharp
public sealed record DomainError(
    string Code,
    string Message,
    ErrorKind Kind);
```
 
Use the factory methods for common categories:
 
```csharp
DomainError.Failure("Orders.SaveFailed", "The order could not be saved.");
DomainError.Validation("Orders.InvalidTotal", "The order total is invalid.");
DomainError.NotFound("Orders.NotFound", "The order was not found.");
DomainError.Conflict("Orders.AlreadySubmitted", "The order was already submitted.");
DomainError.Unauthorized("Auth.Required", "Authentication is required.");
DomainError.Forbidden("Orders.NoAccess", "The user cannot access this order.");
DomainError.Unavailable("Orders.ServiceUnavailable", "The ordering service is unavailable.");
DomainError.TooManyRequests("Orders.RateLimited", "Too many requests.");
DomainError.Timeout("Orders.Timeout", "The operation timed out.");
DomainError.PayloadTooLarge("Orders.FileTooLarge", "The attachment is too large.");
DomainError.UnsupportedMediaType("Orders.FileType", "The file type is not supported.");
DomainError.BusinessRule("Orders.Locked", "A shipped order cannot be edited.");
```
 
### Field-level validation errors
 
The dictionary overload fills `Errors` and uses `General.Validation` as its default code. It throws `ArgumentException` for an empty dictionary.
 
```csharp
var error = DomainError.Validation(new Dictionary<string, string[]>
{
    ["Email"] = ["Email is invalid."]
});
 
Result<User> result = Result<User>.Failure(error);
```
 
Special values:
 
```csharp
DomainError.None       // No error; used by successful results
DomainError.NullValue  // General.NullValue / Validation
```
 
Use `Is(ErrorKind)` or compare `Kind` directly:
 
```csharp
if (error.Is(ErrorKind.NotFound))
{
    // Handle a missing resource.
}
```
 
## ErrorKind
 
Numeric values are a stable public contract.
 
| Number | Value | Meaning |
|---:|---|---|
| 0 | `None` | No error |
| 1 | `Failure` | General or uncategorized failure |
| 2 | `Validation` | Invalid input or violated condition |
| 3 | `NotFound` | Resource or record was not found |
| 4 | `Conflict` | Operation conflicts with existing state |
| 5 | `Unauthorized` | Identity is missing or invalid |
| 6 | `Forbidden` | Identity is valid but lacks permission |
| 7 | `Unavailable` | External dependency or resource is unavailable |
| 8 | `TooManyRequests` | Rate limit exceeded |
| 9 | `Timeout` | Operation took too long |
| 10 | `PayloadTooLarge` | Request body or file is too large |
| 11 | `UnsupportedMediaType` | Content or file type is not supported |
| 12 | `BusinessRule` | Valid input breaks a business rule |
 
## Null-Value Configuration
 
`Success(T)` has a startup-wide null-value policy. Configure it once, before the first result is created:
 
```csharp
ResultSettings.Configure(options =>
{
    options.NullValue = NullValueBehavior.ConvertToFailure;
    options.NullValueError = DomainError.Validation(
        "General.NullValue",
        "A required value was null.");
});
```
 
Supported policies:
 
| Policy | Behavior |
|---|---|
| `Throw` | Default; throws `ArgumentNullException` |
| `ConvertToFailure` | Returns a failed result using `ResultOptions.NullValueError` |
| `Allow` | Returns a successful result that contains `null` |
 
Configuration can only be applied once. Additional calls throw `InvalidOperationException`. `ResultSettings.Reset()` exists for tests and resets and unlocks the internal state.
 
The following implicit conversions are affected by this policy:
 
```csharp
Result<string> result = null!;
```
 
## Implicit Conversions
 
- `DomainError` implicitly converts to failed `Result`
- `DomainError` implicitly converts to failed `Result<T>`
- A non-null value can implicitly convert to successful `Result<T>`
- Under `NullValueBehavior.Allow`, `null` can also implicitly convert to successful `Result<T>`; otherwise the configured policy applies
 
## Complete API Reference
 
### `ResultBase`
 
| Member | Description |
|---|---|
| `IsSuccess` | `true` when the operation succeeded |
| `IsFailure` | `true` when the operation failed |
| `Error` | `DomainError.None` on success, or the failure error |
 
`ResultBase` rejects a successful result that contains an error and rejects a failed result that contains `DomainError.None`.
 
### `Result`
 
| Member | Description |
|---|---|
| `Result.Success()` | Creates a successful result with no value |
| `Result.Failure(error)` | Creates a failed result |
| `Result.Match<TOut>(onSuccess, onFailure)` | Returns a value selected by the result state |
| `Result.Match(onSuccess, onFailure)` | Executes an action selected by the result state |
| `implicit operator Result(DomainError)` | Converts an error into a failed result |
 
### `Result<T>`
 
| Member | Description |
|---|---|
| `Result<T>.Success(value)` | Creates a successful result or applies the null-value policy |
| `Result<T>.Failure(error)` | Creates a failed result with no usable value |
| `Result<T>.FromNullable(value, error)` | Converts `null` to an explicitly supplied failure |
| `Value` | Returns the stored value or throws on failure |
| `Result<T>.Match<TOut>(onSuccess, onFailure)` | Returns a value transformed from success or failure |
| `Result<T>.Match(onSuccess, onFailure)` | Executes an action with the value or error |
| `implicit operator Result<T>(T value)` | Converts a value into a successful result |
| `implicit operator Result<T>(DomainError error)` | Converts an error into a failed result |
 
### `DomainError`
 
| Member | Description |
|---|---|
| `Code` | Stable, machine-readable error identifier |
| `Message` | Human-readable description |
| `Kind` | The `ErrorKind` classification |
| `Errors` | Optional field-level error messages |
| `Is(kind)` | Checks whether the error has a given kind |
| `IsNone()` | Checks whether the error is `DomainError.None` |
 
The predefined factories create validation, lookup, conflict, authentication, authorization, availability, rate-limit, timeout, payload, media-type, business-rule, and general failures.
 
### `ResultSettings`
 
| Member | Description |
|---|---|
| `Configure(Action<ResultOptions>)` | Configures the result policy once at startup |
| `Reset()` | Internal test-only reset that restores defaults and unlocks configuration |
 
## State and Exception Behavior
 
| Situation | Behavior |
|---|---|
| `Result.Success()` | Success with `DomainError.None` |
| `Result.Failure(error)` | Failure containing the supplied error |
| `Result.Failure(DomainError.None)` | Throws `InvalidOperationException` |
| `Result<T>.Success(non-null value)` | Success containing the value |
| `Result<T>.Success(null)` with `Throw` | Throws `ArgumentNullException` |
| `Result<T>.Success(null)` with `ConvertToFailure` | Failure containing `NullValueError` |
| `Result<T>.Success(null)` with `Allow` | Success containing `null` |
| Access `Value` on a failed `Result<T>` | Throws `InvalidOperationException` |
| `Match` with a `null` delegate | Throws `ArgumentNullException` |
| Invalid enum value in null handling | Throws `ArgumentOutOfRangeException` |
| Configure settings after the first result or once configured | Throws `InvalidOperationException` |
 
## Test Report and Coverage
 
The interactive report is published on GitHub Pages:
 
- [Test report and documentation](https://al-hassan-j.github.io/Result-Patern-s/)
 
Latest result: **66/66 passed**, **0 failed**.
 
## Build and Test
 
```powershell
dotnet build ".\Result Patern's.slnx"
dotnet test ".\Result Pattern Tests\Gilgamesh.Results.Tests.csproj"
```
 
## License
 
See [LICENSE](LICENSE).
 
---
 
# العربية
 
## نظرة عامة
 
مكتبة **Gilgamesh.Results** خفيفة وتعمل على `.NET 10.0` لتصميم نتائج العمليات باستخدام `Result` و`Result<T>` بدلاً من الاعتماد على الاستثناءات لحالات الفشل المتوقعة.
 
## المساحات الاسمية
 
```csharp
using Gilgamesh.Results;
using Gilgamesh.Results.Errors;
using Gilgamesh.Results.Configuration;
```
 
- الأنواع الأساسية `Result` و`Result<T>` و`ResultBase` توجد في `Gilgamesh.Results`.
- الأخطاء والتصنيفات توجد في `Gilgamesh.Results.Errors`.
- إعدادات القيم الفارغة توجد في `Gilgamesh.Results.Configuration`.
 
## إنشاء نتيجة من دون قيمة
 
```csharp
Result success = Result.Success();
 
Result failure = Result.Failure(
    DomainError.Validation("Users.InvalidId", "معرّف المستخدم غير صالح."));
```
 
يمكن إرجاع `DomainError` مباشرة بسبب التحويل الضمني إلى `Result` فاشلة:
 
```csharp
Result DeleteUser(Guid id)
{
    if (id == Guid.Empty)
        return DomainError.Validation("Users.InvalidId", "معرّف المستخدم غير صالح.");
 
    return Result.Success();
}
```
 
## إنشاء نتيجة بقيمة
 
```csharp
var success = Result<int>.Success(42);
 
var failure = Result<User>.Failure(
    DomainError.NotFound("Users.NotFound", "المستخدم غير موجود."));
 
Result<string> implicitResult = "تمت العملية";
```
 
يجب التحقق من الحالة قبل قراءة `Value`:
 
```csharp
if (result.IsSuccess)
    Console.WriteLine(result.Value);
else
    Console.WriteLine(result.Error.Message);
```
 
قراءة `Value` من نتيجة فاشلة ترمي `InvalidOperationException`.
 
## تحويل قيمة قابلة لأن تكون فارغة
 
```csharp
Result<User> result = Result<User>.FromNullable(
    user,
    DomainError.NotFound("Users.NotFound", "المستخدم غير موجود."));
```
 
هذه الدالة تستخدم الخطأ الممرر صراحةً ولا تعتمد على إعدادات القيم الفارغة العامة.
 
## مطابقة النتيجة Match
 
```csharp
string output = result.Match(
    onSuccess: value => $"القيمة: {value}",
    onFailure: error => $"خطأ: {error.Message}");
 
result.Match(
    onSuccess: value => Console.WriteLine(value),
    onFailure: error => Console.WriteLine(error.Message));
```
 
هناك أيضًا تحميلات مناسبة لـ`Result` من دون قيمة.
 
## الأخطاء والتصنيفات
 
```csharp
var error = DomainError.NotFound(
    "Users.NotFound",
    "المستخدم غير موجود.");
 
if (error.Is(ErrorKind.NotFound))
{
    // معالجة عنصر غير موجود.
}
```
 
تصنيفات `ErrorKind` المتاحة:
 
- `None`
- `Failure`
- `Validation`
- `NotFound`
- `Conflict`
- `Unauthorized`
- `Forbidden`
- `Unavailable`
- `TooManyRequests`
- `Timeout`
- `PayloadTooLarge`
- `UnsupportedMediaType`
- `BusinessRule`
 
## إعداد القيم الفارغة
 
يُضبط إعداد القيم الفارغة مرة واحدة عند بدء تشغيل التطبيق، وقبل إنشاء أي نتيجة:
 
```csharp
ResultSettings.Configure(options =>
{
    options.NullValue = NullValueBehavior.ConvertToFailure;
    options.NullValueError = DomainError.Validation(
        "General.NullValue",
        "القيمة المطلوبة فارغة.");
});
```
 
القيم المتاحة لـ`NullValueBehavior`:
 
| القيمة | السلوك |
|---|---|
| `Throw` | الافتراضي؛ يرمي `ArgumentNullException` |
| `ConvertToFailure` | يعيد نتيجة فاشلة باستخدام `NullValueError` |
| `Allow` | يسمح بقيمة فارغة ويحتفظ بحالة نجاح |
 
أي محاولة لإعادة تكوين الإعدادات بعد قفلها ترمي `InvalidOperationException`. دالة `Reset` موجودة للاختبارات لإعادة الحالة وفتح التكوين مجددًا.
 
## البناء والاختبارات
 
```powershell
dotnet build ".\Result Patern's.slnx"
dotnet test ".\Result Pattern Tests\Gilgamesh.Results.Tests.csproj"
```
 
### مرجع الاختبارات
 
التقرير التفاعلي منشور على GitHub Pages:
 
- [تقرير الاختبارات والتوثيق](https://al-hassan-j.github.io/Result-Patern-s/)
 
المشروع اجتاز حاليًا 66 اختبارًا من 66.
 
