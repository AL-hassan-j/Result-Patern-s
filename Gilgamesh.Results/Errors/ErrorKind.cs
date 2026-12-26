namespace Gilgamesh.Results.Errors;

/// <summary>Error category. Numeric values are a public contract: never change or reuse them.</summary>
public enum ErrorKind
{
    /// <summary>No error.</summary>
    None = 0,
    /// <summary>General or uncategorized failure (500).</summary>
    Failure = 1,
    /// <summary>Missing or invalid input (400).</summary>
    Validation = 2,
    /// <summary>Resource not found (404).</summary>
    NotFound = 3,
    /// <summary>Duplicate or conflicting state (409).</summary>
    Conflict = 4,
    /// <summary>Missing or invalid authentication (401).</summary>
    Unauthorized = 5,
    /// <summary>Authenticated but not permitted (403).</summary>
    Forbidden = 6,
    /// <summary>Service or dependency unavailable (503).</summary>
    Unavailable = 7,
    /// <summary>Rate limit exceeded (429).</summary>
    TooManyRequests = 8,
    /// <summary>The operation timed out (504).</summary>
    Timeout = 9,
    /// <summary>Request body or file too large (413).</summary>
    PayloadTooLarge = 10,
    /// <summary>Unsupported content or file type (415).</summary>
    UnsupportedMediaType = 11,
    /// <summary>Valid input that breaks a business rule (422).</summary>
    BusinessRule = 12,
}