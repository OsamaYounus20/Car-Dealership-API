using CarDealership.Core.Entities;
using CarDealership.Core.Interfaces;
using CarDealership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Infrastructure.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly ApplicationDbContext _context;

    public OtpRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OtpCode?> GetLatestByEmailAndPurposeAsync(string email, string purpose)
    {
        return await _context.OtpCodes
            .Where(o => o.Email == email && o.Purpose == purpose && !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<OtpCode> CreateAsync(OtpCode otpCode)
    {
        _context.OtpCodes.Add(otpCode);
        await _context.SaveChangesAsync();
        return otpCode;
    }

    public async Task MarkAsUsedAsync(int otpId)
    {
        var otp = await _context.OtpCodes.FindAsync(otpId);
        if (otp != null)
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task CleanupExpiredOtpsAsync()
    {
        var expiredOtps = await _context.OtpCodes
            .Where(o => o.ExpiresAt < DateTime.UtcNow || o.IsUsed)
            .ToListAsync();

        if (expiredOtps.Any())
        {
            _context.OtpCodes.RemoveRange(expiredOtps);
            await _context.SaveChangesAsync();
        }
    }
}

