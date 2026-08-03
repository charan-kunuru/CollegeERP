using Microsoft.AspNetCore.Http;

namespace CollegeERP.Application.Common.Exceptions;

public class UnauthorizedException : BaseException
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status401Unauthorized;
}