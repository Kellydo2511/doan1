using BookingOderApi.Application.Common;

namespace BookingOderApi.Application.Exceptions;

public class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message = "Invalid username or password.")
        : base(message, 401)
    {
    }
}

public class ForbiddenException : ApiException
{
    public ForbiddenException(string message = "Access denied.")
        : base(message, 403)
    {
    }
}

public class NotFoundException : ApiException
{
    public NotFoundException(string message = "Resource not found.")
        : base(message, 404)
    {
    }
}

public class ConflictException : ApiException
{
    public ConflictException(string message = "Resource already exists.")
        : base(message, 409)
    {
    }
}
