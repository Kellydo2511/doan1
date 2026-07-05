namespace BookingOderApi.Application.Common;

/// <summary>
/// Standard API response wrapper.
/// </summary>
/// <typeparam name="T">Payload type.</typeparam>
public class ApiResponse<T>
{
    /// <summary>Indicates whether the request succeeded.</summary>
    public bool Success { get; set; }

    /// <summary>Human-readable message.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Response payload.</summary>
    public T? Data { get; set; }

    /// <summary>Creates a successful response.</summary>
    public static ApiResponse<T> Ok(T? data, string message = "Success")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>Creates a failed response.</summary>
    public static ApiResponse<T> Fail(string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default
        };
    }
}

/// <summary>Standard API response without typed payload.</summary>
public class ApiResponse : ApiResponse<object>
{
    /// <summary>Creates a successful response.</summary>
    public static ApiResponse Ok(string message = "Success")
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Data = null
        };
    }

    /// <summary>Creates a failed response.</summary>
    public new static ApiResponse Fail(string message)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            Data = null
        };
    }
}
