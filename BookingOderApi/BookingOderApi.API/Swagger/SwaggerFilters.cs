using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BookingOderApi.API.Swagger;

internal sealed class ApiResponseExampleOperationFilter : IOperationFilter
{
    private static readonly Dictionary<int, string> StatusDescriptions = new()
    {
        [StatusCodes.Status200OK] = "Success",
        [StatusCodes.Status400BadRequest] = "Bad Request - Validation failed or invalid business rule",
        [StatusCodes.Status401Unauthorized] = "Unauthorized - Missing or invalid JWT token",
        [StatusCodes.Status403Forbidden] = "Forbidden - Insufficient role or permission",
        [StatusCodes.Status404NotFound] = "Not Found - Resource does not exist",
        [StatusCodes.Status409Conflict] = "Conflict - Duplicate resource or invalid state"
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var responseAttributes = context.MethodInfo
            .GetCustomAttributes(true)
            .OfType<ProducesResponseTypeAttribute>()
            .ToList();

        foreach (var attribute in responseAttributes)
        {
            var statusCode = attribute.StatusCode.ToString();
            if (!operation.Responses.TryGetValue(statusCode, out var response))
            {
                continue;
            }

            if (StatusDescriptions.TryGetValue(attribute.StatusCode, out var description))
            {
                response.Description = description;
            }

            var example = OpenApiExampleFactory.GetExample(attribute.Type, attribute.StatusCode);
            if (example is null)
            {
                continue;
            }

            response.Content ??= new Dictionary<string, OpenApiMediaType>();
            if (!response.Content.ContainsKey("application/json"))
            {
                response.Content["application/json"] = new OpenApiMediaType();
            }

            response.Content["application/json"].Example = example;
        }
    }
}

internal sealed class JwtAuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var endpointMetadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        var allowAnonymous = endpointMetadata.OfType<AllowAnonymousAttribute>().Any();
        var requiresAuthorization = endpointMetadata.OfType<AuthorizeAttribute>().Any()
            || (context.MethodInfo.DeclaringType?.GetCustomAttributes(typeof(AuthorizeAttribute), true).Any() ?? false);

        operation.Security ??= new List<OpenApiSecurityRequirement>();

        if (allowAnonymous)
        {
            operation.Security.Clear();
            return;
        }

        if (requiresAuthorization)
        {
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        }
    }
}

internal sealed class SwaggerTagDescriptionsDocumentFilter : IDocumentFilter
{
    private static readonly Dictionary<string, string> TagDescriptions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Auth"] = "Authentication, registration and account password management.",
        ["Categories"] = "Category CRUD for administrators.",
        ["Products"] = "Product CRUD for administrators.",
        ["Orders"] = "Order creation and listing for staff and administrators.",
        ["Payments"] = "Manual payment processing without payment gateway.",
        ["Users"] = "User management for administrators.",
        ["Dashboard"] = "Dashboard statistics and revenue reports.",
        ["Health"] = "API health check endpoint."
    };

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Tags is null)
        {
            return;
        }

        foreach (var tag in swaggerDoc.Tags)
        {
            if (TagDescriptions.TryGetValue(tag.Name, out var description))
            {
                tag.Description = description;
            }
        }
    }
}
