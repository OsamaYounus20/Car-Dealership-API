using CarDealership.Core.DTOs;

namespace CarDealership.Core.Interfaces;

public interface IUserService
{
    Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
}

