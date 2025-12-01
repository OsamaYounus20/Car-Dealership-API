using CarDealership.Core.Entities;

namespace CarDealership.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(User user);
    Task<IEnumerable<User>> GetAllCustomersAsync();
    Task<bool> EmailExistsAsync(string email);
}

