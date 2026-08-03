using CollegeERP.Shared.Enums;

namespace CollegeERP.Application.Authentication.Interfaces;

public interface IOtpService
{
    Task<string> GenerateOtpAsync();

    Task SaveOtpAsync(
        string userId,
        string otp,
        OtpPurpose purpose,
        int expiryMinutes = 5);

    Task<bool> VerifyOtpAsync(
        string userId,
        string otp,
        OtpPurpose purpose);

    Task MarkOtpAsUsedAsync(
        string userId,
        string otp,
        OtpPurpose purpose);

    Task RemoveExpiredOtpsAsync();
}