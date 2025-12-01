using CarDealership.Core.DTOs;
using CarDealership.Core.Entities;
using CarDealership.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CarDealership.Infrastructure.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IOtpService _otpService;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(
        IVehicleRepository vehicleRepository,
        IOtpService otpService,
        ILogger<VehicleService> logger)
    {
        _vehicleRepository = vehicleRepository;
        _otpService = otpService;
        _logger = logger;
    }

    public async Task<VehicleDto> CreateVehicleAsync(CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            Make = dto.Make,
            Model = dto.Model,
            Year = dto.Year,
            Price = dto.Price,
            Color = dto.Color,
            Mileage = dto.Mileage,
            Chassis = dto.Chassis,
            Description = dto.Description ?? string.Empty,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        var createdVehicle = await _vehicleRepository.CreateAsync(vehicle);
        _logger.LogInformation("Vehicle created: {Make} {Model} ({Id})", createdVehicle.Make, createdVehicle.Model, createdVehicle.Id);

        return MapToDto(createdVehicle);
    }

    public async Task<VehicleDto?> GetVehicleByIdAsync(int id)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(id);
        return vehicle == null ? null : MapToDto(vehicle);
    }

    public async Task<IEnumerable<VehicleDto>> GetAllVehiclesAsync(VehicleFilterDto? filter = null)
    {
        var vehicles = await _vehicleRepository.GetAllAsync(filter);
        return vehicles.Select(MapToDto);
    }

    public async Task<VehicleDto?> UpdateVehicleAsync(int id, UpdateVehicleDto dto, string email)
    {
        // Validate OTP for Update Vehicle
        var isValidOtp = await _otpService.ValidateOtpAsync(email, dto.OtpCode, "UpdateVehicle");
        if (!isValidOtp)
        {
            throw new UnauthorizedAccessException("Invalid or expired OTP code");
        }

        var vehicle = await _vehicleRepository.GetByIdAsync(id);
        if (vehicle == null)
        {
            return null;
        }

        // Update only provided fields
        if (!string.IsNullOrWhiteSpace(dto.Make))
            vehicle.Make = dto.Make;
        if (!string.IsNullOrWhiteSpace(dto.Model))
            vehicle.Model = dto.Model;
        if (dto.Year.HasValue)
            vehicle.Year = dto.Year.Value;
        if (dto.Price.HasValue)
            vehicle.Price = dto.Price.Value;
        if (!string.IsNullOrWhiteSpace(dto.Color))
            vehicle.Color = dto.Color;
        if (dto.Mileage.HasValue)
            vehicle.Mileage = dto.Mileage.Value;
        if (!string.IsNullOrWhiteSpace(dto.Chassis))
            vehicle.Chassis = dto.Chassis;
        if (dto.Description != null)
            vehicle.Description = dto.Description;
        if (dto.IsAvailable.HasValue)
            vehicle.IsAvailable = dto.IsAvailable.Value;

        vehicle.UpdatedAt = DateTime.UtcNow;

        var updatedVehicle = await _vehicleRepository.UpdateAsync(vehicle);
        _logger.LogInformation("Vehicle updated: {Id} by {Email}", id, email);

        return MapToDto(updatedVehicle);
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        var result = await _vehicleRepository.DeleteAsync(id);
        if (result)
        {
            _logger.LogInformation("Vehicle deleted: {Id}", id);
        }
        return result;
    }

    private static VehicleDto MapToDto(Vehicle vehicle)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            Make = vehicle.Make,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Price = vehicle.Price,
            Color = vehicle.Color,
            Mileage = vehicle.Mileage,
            Chassis = vehicle.Chassis,
            Description = vehicle.Description,
            IsAvailable = vehicle.IsAvailable
        };
    }
}

