using CarDealership.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CarDealership.Infrastructure.Services;

public class OtpService : IOtpService
{
    private readonly IOtpRepository _otpRepository;
    private readonly ILogger<OtpService> _logger;
    private const int OTP_EXPIRY_MINUTES = 10;
    private const int OTP_LENGTH = 6;

    public OtpService(IOtpRepository otpRepository, ILogger<OtpService> logger)
    {
        _otpRepository = otpRepository;
        _logger = logger;
    }

    public async Task<string> GenerateOtpAsync(string email, string purpose)
    {
        // Cleanup expired OTPs
        await _otpRepository.CleanupExpiredOtpsAsync();

        // Generate random 6-digit OTP
        var random = new Random();
        var otpCode = random.Next(100000, 999999).ToString();

        var otp = new CarDealership.Core.Entities.OtpCode
        {
            Email = email,
            Code = otpCode,
            Purpose = purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        await _otpRepository.CreateAsync(otp);

        // Simulate OTP delivery (console output as per requirements)
        _logger.LogInformation("OTP Generated for {Email} - Purpose: {Purpose} - Code: {Code} (Expires in {Minutes} minutes)", 
            email, purpose, otpCode, OTP_EXPIRY_MINUTES);
        
        Console.WriteLine($"\n=== OTP DELIVERY SIMULATION ===");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Purpose: {purpose}");
        Console.WriteLine($"OTP Code: {otpCode}");
        Console.WriteLine($"Expires at: {otp.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC");
        Console.WriteLine($"==============================\n");

        return otpCode;
    }

    public async Task<bool> ValidateOtpAsync(string email, string code, string purpose)
    {
        var otp = await _otpRepository.GetLatestByEmailAndPurposeAsync(email, purpose);

        if (otp == null)
        {
            _logger.LogWarning("OTP not found for {Email} with purpose {Purpose}", email, purpose);
            return false;
        }

        if (otp.IsUsed)
        {
            _logger.LogWarning("OTP already used for {Email} with purpose {Purpose}", email, purpose);
            return false;
        }

        if (otp.ExpiresAt < DateTime.UtcNow)
        {
            _logger.LogWarning("OTP expired for {Email} with purpose {Purpose}", email, purpose);
            return false;
        }

        if (otp.Code != code)
        {
            _logger.LogWarning("Invalid OTP code for {Email} with purpose {Purpose}", email, purpose);
            return false;
        }

        // Mark OTP as used
        await _otpRepository.MarkAsUsedAsync(otp.Id);
        _logger.LogInformation("OTP validated successfully for {Email} with purpose {Purpose}", email, purpose);

        return true;
    }
}

