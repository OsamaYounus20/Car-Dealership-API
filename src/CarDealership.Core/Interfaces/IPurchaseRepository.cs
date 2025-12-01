using CarDealership.Core.Entities;

namespace CarDealership.Core.Interfaces;

public interface IPurchaseRepository
{
    Task<Purchase?> GetByIdAsync(int id);
    Task<IEnumerable<Purchase>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<Purchase>> GetAllPendingAsync();
    Task<Purchase> CreateAsync(Purchase purchase);
    Task<Purchase> UpdateAsync(Purchase purchase);
}

