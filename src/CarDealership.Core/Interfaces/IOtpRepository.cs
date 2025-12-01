using CarDealership.Core.Entities;

namespace CarDealership.Core.Interfaces;

public interface IOtpRepository
{
    Task<OtpCode?> GetLatestByEmailAndPurposeAsync(string email, string purpose);
    Task<OtpCode> CreateAsync(OtpCode otpCode);
    Task MarkAsUsedAsync(int otpId);
    Task CleanupExpiredOtpsAsync();
}

