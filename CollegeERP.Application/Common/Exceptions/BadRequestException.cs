using Microsoft.AspNetCore.Http;

namespace CollegeERP.Application.Common.Exceptions;

public class BadRequestException : BaseException
{
    public BadRequestException(string message)
        : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
}