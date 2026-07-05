using System.Text.Json;
using BookingOderApi.Application.Common;
using Microsoft.OpenApi.Any;

namespace BookingOderApi.API.Swagger;

internal static class OpenApiExampleFactory
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static IOpenApiAny FromObject(object value)
    {
        var json = JsonSerializer.Serialize(value, SerializerOptions);
        using var document = JsonDocument.Parse(json);
        return ToOpenApiAny(document.RootElement);
    }

    public static IOpenApiAny Success(object? data, string message = "Success")
    {
        return FromObject(new { success = true, message, data });
    }

    public static IOpenApiAny Fail(string message)
    {
        return FromObject(new { success = false, message, data = (object?)null });
    }

    public static IOpenApiAny? GetExample(Type responseType, int statusCode)
    {
        if (statusCode >= 400)
        {
            return Fail(GetErrorMessage(statusCode));
        }

        if (!responseType.IsGenericType ||
            responseType.GetGenericTypeDefinition() != typeof(ApiResponse<>))
        {
            return Success(null);
        }

        var dataType = responseType.GetGenericArguments()[0];
        var data = SampleDataProvider.GetSample(dataType);
        return Success(data, GetSuccessMessage(dataType));
    }

    private static string GetErrorMessage(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Validation failed or invalid request.",
        StatusCodes.Status401Unauthorized => "Unauthorized. Invalid credentials or token.",
        StatusCodes.Status403Forbidden => "Forbidden. You do not have permission.",
        StatusCodes.Status404NotFound => "Resource not found.",
        StatusCodes.Status409Conflict => "Conflict. Resource already exists or invalid state.",
        _ => "Request failed."
    };

    private static string GetSuccessMessage(Type dataType) => dataType.Name switch
    {
        "AuthResponseDto" => "Login successful.",
        "CategoryDto" => "Category created successfully.",
        "ProductDto" => "Product created successfully.",
        "OrderDto" => "Order created successfully.",
        "PaymentDto" => "Payment processed successfully.",
        "UserManagementDto" => "User updated successfully.",
        _ => "Success"
    };

    private static IOpenApiAny ToOpenApiAny(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Object => ToOpenApiObject(element),
        JsonValueKind.Array => ToOpenApiArray(element),
        JsonValueKind.String => new OpenApiString(element.GetString()),
        JsonValueKind.Number when element.TryGetInt64(out var longValue) => new OpenApiLong(longValue),
        JsonValueKind.Number => new OpenApiDouble(element.GetDouble()),
        JsonValueKind.True => new OpenApiBoolean(true),
        JsonValueKind.False => new OpenApiBoolean(false),
        JsonValueKind.Null => new OpenApiNull(),
        _ => new OpenApiNull()
    };

    private static OpenApiObject ToOpenApiObject(JsonElement element)
    {
        var obj = new OpenApiObject();
        foreach (var property in element.EnumerateObject())
        {
            obj[property.Name] = ToOpenApiAny(property.Value);
        }

        return obj;
    }

    private static OpenApiArray ToOpenApiArray(JsonElement element)
    {
        var array = new OpenApiArray();
        foreach (var item in element.EnumerateArray())
        {
            array.Add(ToOpenApiAny(item));
        }

        return array;
    }
}
