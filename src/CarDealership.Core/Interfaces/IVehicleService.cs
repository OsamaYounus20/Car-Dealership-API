using CarDealership.Core.DTOs;

namespace CarDealership.Core.Interfaces;

public interface IVehicleService
{
    Task<VehicleDto> CreateVehicleAsync(CreateVehicleDto dto);
    Task<VehicleDto?> GetVehicleByIdAsync(int id);
    Task<IEnumerable<VehicleDto>> GetAllVehiclesAsync(VehicleFilterDto? filter = null);
    Task<VehicleDto?> UpdateVehicleAsync(int id, UpdateVehicleDto dto, string email);
    Task<bool> DeleteVehicleAsync(int id);
}

