namespace CollegeERP.Application.Authentication.DTOs;

public class ResetPasswordDto
{
    public string Username { get; set; } = string.Empty;

    public string ResetToken { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}