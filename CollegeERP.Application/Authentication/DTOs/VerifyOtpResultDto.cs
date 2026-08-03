namespace CollegeERP.Application.Authentication.DTOs;

public class VerifyOtpResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? ResetToken { get; set; }
}