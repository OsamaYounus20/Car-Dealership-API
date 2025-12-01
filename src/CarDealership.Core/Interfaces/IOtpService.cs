namespace CarDealership.Core.Interfaces;

public interface IOtpService
{
    Task<string> GenerateOtpAsync(string email, string purpose);
    Task<bool> ValidateOtpAsync(string email, string code, string purpose);
}

