using CarDealership.Core.DTOs;
using CarDealership.Core.Entities;

namespace CarDealership.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<string> GenerateTokenAsync(User user);
}

