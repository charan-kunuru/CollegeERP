using CollegeERP.Application.Authentication.DTOs;
using CollegeERP.Application.Authentication.Interfaces;
using CollegeERP.Application.DTOs;
using CollegeERP.Application.Email.DTOs;
using CollegeERP.Application.Email.Interfaces;
using CollegeERP.Shared.Enums;
using Microsoft.AspNetCore.Identity;

namespace CollegeERP.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        IOtpService otpService,
        IEmailService emailService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _otpService = otpService;
        _emailService = emailService;
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto request)
    {
        // Step 1 - Find user
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user == null)
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "Invalid username or password."
            };
        }

        // Step 2 - Verify password
        var signInResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        // Step 3 - Check lockout
        if (signInResult.IsLockedOut)
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "Your account is temporarily locked. Please try again later."
            };
        }

        // Step 4 - Invalid password
        if (!signInResult.Succeeded)
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "Invalid username or password."
            };
        }

        // Step 5 - Check active
        if (!user.IsActive)
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "Your account has been disabled."
            };
        }

        // Step 6 - Must change password
        if (user.MustChangePassword)
        {
            return new LoginResultDto
            {
                Success = true,
                MustChangePassword = true,
                Message = "Please change your password."
            };
        }

        // Step 7 - Get role
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(role))
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "No role assigned to this user."
            };
        }

        // Step 8 - Create JWT DTO
        var jwtUser = new JwtUserDto
        {
            UserId = user.Id,
            UserName = user.UserName!,
            FullName = user.FullName,
            Role = role
        };

        // Step 9 - Generate token
        var token = await _jwtService.GenerateTokenAsync(jwtUser);

        // Step 10 - Update last login
        user.LastLogin = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Step 11 - Return success
        return new LoginResultDto
        {
            Success = true,
            Message = "Login successful.",
            Token = token,
            Role = role,
            MustChangePassword = false
        };
    }

    public async Task ChangePasswordAsync(ChangePasswordDto request)
    {
        // Step 1 - Find user
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user == null)
        {
            throw new Exception("Invalid username.");
        }

        // Step 2 - Validate passwords
        if (request.NewPassword != request.ConfirmPassword)
        {
            throw new Exception("Passwords do not match.");
        }

        // Step 3 - Change password
        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            throw new Exception(result.Errors.First().Description);
        }

        // Step 4 - Clear first login flag
        user.MustChangePassword = false;

        await _userManager.UpdateAsync(user);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto request)
    {
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user == null)
        {
            throw new Exception("Invalid username.");
        }

        if (!user.IsActive)
        {
            throw new Exception("Your account has been disabled.");
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new Exception("No email address is associated with this account.");
        }

        var otp = await _otpService.GenerateOtpAsync();

        await _otpService.SaveOtpAsync(
            user.Id,
            otp,
            OtpPurpose.PasswordReset);

        var email = new EmailRequestDto
        {
            To = user.Email,
            Subject = "College ERP - Password Reset OTP",
            Body = $@"
            <h2>Password Reset</h2>

            <p>Hello {user.FullName},</p>

            <p>Your OTP is:</p>

            <h1>{otp}</h1>

            <p>This OTP is valid for <b>5 minutes</b>.</p>

            <p>If you did not request this, please ignore this email.</p>",
            IsHtml = true
        };

        await _emailService.SendEmailAsync(email);
    }

    public async Task<VerifyOtpResultDto> VerifyOtpAsync(VerifyOtpDto request)
    {
        // Step 1 - Find user
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user == null)
        {
            return new VerifyOtpResultDto
            {
                Success = false,
                Message = "Invalid username."
            };
        }

        // Step 2 - Verify OTP
        var isValid = await _otpService.VerifyOtpAsync(
            user.Id,
            request.Otp,
            OtpPurpose.PasswordReset);

        if (!isValid)
        {
            return new VerifyOtpResultDto
            {
                Success = false,
                Message = "Invalid or expired OTP."
            };
        }

        // Step 3 - Mark OTP as used
        await _otpService.MarkOtpAsUsedAsync(
            user.Id,
            request.Otp,
            OtpPurpose.PasswordReset);

        // Step 4 - Generate Identity Password Reset Token
        var resetToken =
            await _userManager.GeneratePasswordResetTokenAsync(user);

        // Step 5 - Return Result
        return new VerifyOtpResultDto
        {
            Success = true,
            Message = "OTP verified successfully.",
            ResetToken = resetToken
        };
    }
    public async Task ResetPasswordAsync(ResetPasswordDto request)
    {
        // Step 1 - Find user
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user == null)
        {
            throw new Exception("Invalid username.");
        }

        // Step 2 - Validate passwords
        if (request.NewPassword != request.ConfirmPassword)
        {
            throw new Exception("Passwords do not match.");
        }

        // Step 3 - Reset password using the token returned after OTP verification
        var result = await _userManager.ResetPasswordAsync(
            user,
            request.ResetToken,
            request.NewPassword);

        if (!result.Succeeded)
        {
            throw new Exception(result.Errors.First().Description);
        }

        // Step 4 - Clear first-login password change flag
        user.MustChangePassword = false;

        await _userManager.UpdateAsync(user);
    }
}