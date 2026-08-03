using Microsoft.AspNetCore.Http;

namespace CollegeERP.Application.Common.Exceptions;

public class ConflictException : BaseException
{
    public ConflictException(string message)
        : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status409Conflict;
}