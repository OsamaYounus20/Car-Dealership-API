using CarDealership.Core.Entities;
using CarDealership.Core.Interfaces;
using CarDealership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly ApplicationDbContext _context;

    public PurchaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Purchase?> GetByIdAsync(int id)
    {
        return await _context.Purchases
            .Include(p => p.Vehicle)
            .Include(p => p.Customer)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Purchase>> GetByCustomerIdAsync(int customerId)
    {
        return await _context.Purchases
            .Include(p => p.Vehicle)
            .Include(p => p.Customer)
            .Where(p => p.CustomerId == customerId)
            .OrderByDescending(p => p.RequestedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Purchase>> GetAllPendingAsync()
    {
        return await _context.Purchases
            .Include(p => p.Vehicle)
            .Include(p => p.Customer)
            .Where(p => p.Status == "Pending")
            .OrderBy(p => p.RequestedAt)
            .ToListAsync();
    }

    public async Task<Purchase> CreateAsync(Purchase purchase)
    {
        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }

    public async Task<Purchase> UpdateAsync(Purchase purchase)
    {
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }
}

