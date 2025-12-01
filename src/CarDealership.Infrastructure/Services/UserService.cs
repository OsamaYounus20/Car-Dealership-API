using CarDealership.Core.DTOs;
using CarDealership.Core.Interfaces;

namespace CarDealership.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _userRepository.GetAllCustomersAsync();
        return customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            Username = c.Username,
            Email = c.Email,
            Role = c.Role,
            CreatedAt = c.CreatedAt
        });
    }
}

