namespace CollegeERP.Application.Common.Models;

public class ErrorResponse
{
    public int StatusCode { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    public string? Path { get; set; }
}