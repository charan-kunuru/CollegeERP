using CollegeERP.Domain.Common;
using CollegeERP.Shared.Enums;

namespace CollegeERP.Domain.Entities;

public class UserOtp : BaseEntity
{
    // Identity User Id
    public string UserId { get; set; } = string.Empty;

    // Six-digit OTP
    public string Otp { get; set; } = string.Empty;

    // Password Reset / Email Verification / Login Verification
    public OtpPurpose Purpose { get; set; }

    // OTP expiry time
    public DateTime ExpiresAt { get; set; }

    // Prevent OTP reuse
    public bool IsUsed { get; set; } = false;
}