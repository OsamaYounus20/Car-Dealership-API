using CarDealership.Core.DTOs;
using CarDealership.Core.Entities;
using CarDealership.Core.Interfaces;
using CarDealership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        return await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync(VehicleFilterDto? filter = null)
    {
        var query = _context.Vehicles.AsQueryable();

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Make))
                query = query.Where(v => v.Make.Contains(filter.Make));

            if (!string.IsNullOrWhiteSpace(filter.Model))
                query = query.Where(v => v.Model.Contains(filter.Model));

            if (filter.MinYear.HasValue)
                query = query.Where(v => v.Year >= filter.MinYear.Value);

            if (filter.MaxYear.HasValue)
                query = query.Where(v => v.Year <= filter.MaxYear.Value);

            if (filter.MinPrice.HasValue)
                query = query.Where(v => v.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(v => v.Price <= filter.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(filter.Color))
                query = query.Where(v => v.Color.Contains(filter.Color));

            if (filter.IsAvailable.HasValue)
                query = query.Where(v => v.IsAvailable == filter.IsAvailable.Value);
        }

        return await query.OrderBy(v => v.CreatedAt).ToListAsync();
    }

    public async Task<Vehicle> CreateAsync(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task<Vehicle> UpdateAsync(Vehicle vehicle)
    {
        vehicle.UpdatedAt = DateTime.UtcNow;
        _context.Vehicles.Update(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
            return false;

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return true;
    }
}

