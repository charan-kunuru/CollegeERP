using CollegeERP.Application.Authentication.DTOs;
using CollegeERP.Application.Authentication.Interfaces;
using CollegeERP.Application.Email.DTOs;
using CollegeERP.Application.Email.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CollegeERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IEmailService _emailService;

    public AccountController(
        IAuthService authService,
        IEmailService emailService)
    {
        _authService = authService;
        _emailService = emailService;
    }

    // ---------------- LOGIN ----------------

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }

    // ---------------- TEST EMAIL ----------------

    [HttpGet("test-email")]
    public async Task<IActionResult> TestEmail()
    {
        await _emailService.SendEmailAsync(new EmailRequestDto
        {
            To = "wijayapawane22@gmail.com",
            Subject = "College ERP Test",
            Body = "<h2>Hi Pavz just for fun</h2>"
        });

        return Ok("Email Sent Successfully.");
    }

    // ---------------- FORGOT PASSWORD ----------------

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto request)
    {
        await _authService.ForgotPasswordAsync(request);

        return Ok(new
        {
            Message = "OTP has been sent to your registered email."
        });
    }

    // ---------------- VERIFY OTP ----------------

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpDto request)
    {
        var result = await _authService.VerifyOtpAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    // ---------------- RESET PASSWORD ----------------

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
    {
        await _authService.ResetPasswordAsync(request);

        return Ok(new
        {
            Message = "Password has been reset successfully."
        });
    }
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto request)
    {
        await _authService.ChangePasswordAsync(request);

        return Ok(new
        {
            Message = "Password changed successfully."
        });
    }
}