using CollegeERP.Application.Authentication.Interfaces;
using CollegeERP.Domain.Entities;
using CollegeERP.Infrastructure.Data;
using CollegeERP.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CollegeERP.Infrastructure.OTP;

public class OtpService : IOtpService
{
    private readonly ApplicationDbContext _context;

    public OtpService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<string> GenerateOtpAsync()
    {
        var otp = RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString();

        return Task.FromResult(otp);
    }

    public async Task SaveOtpAsync(
        string userId,
        string otp,
        OtpPurpose purpose,
        int expiryMinutes = 5)
    {
        // Mark previous unused OTPs as used
        var existingOtps = await _context.UserOtps
            .Where(x =>
                x.UserId == userId &&
                x.Purpose == purpose &&
                !x.IsUsed)
            .ToListAsync();

        foreach (var item in existingOtps)
        {
            item.IsUsed = true;
        }

        var entity = new UserOtp
        {
            UserId = userId,
            Otp = otp,
            Purpose = purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes),
            IsUsed = false
        };

        _context.UserOtps.Add(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> VerifyOtpAsync(
        string userId,
        string otp,
        OtpPurpose purpose)
    {
        var entity = await _context.UserOtps
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.Otp == otp &&
                x.Purpose == purpose &&
                !x.IsUsed);

        if (entity == null)
            return false;

        if (entity.ExpiresAt < DateTime.UtcNow)
            return false;

        return true;
    }

    public async Task MarkOtpAsUsedAsync(
        string userId,
        string otp,
        OtpPurpose purpose)
    {
        var entity = await _context.UserOtps
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.Otp == otp &&
                x.Purpose == purpose &&
                !x.IsUsed);

        if (entity == null)
            return;

        entity.IsUsed = true;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveExpiredOtpsAsync()
    {
        var expiredOtps = await _context.UserOtps
            .Where(x =>
                x.ExpiresAt < DateTime.UtcNow &&
                !x.IsUsed)
            .ToListAsync();

        foreach (var otp in expiredOtps)
        {
            otp.IsUsed = true;
        }

        await _context.SaveChangesAsync();
    }
}