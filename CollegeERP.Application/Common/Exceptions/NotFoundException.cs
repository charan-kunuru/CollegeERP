using Microsoft.AspNetCore.Http;

namespace CollegeERP.Application.Common.Exceptions;

public class NotFoundException : BaseException
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status404NotFound;
}