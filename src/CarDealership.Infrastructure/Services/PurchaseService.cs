using CarDealership.Core.DTOs;
using CarDealership.Core.Entities;
using CarDealership.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CarDealership.Infrastructure.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IOtpService _otpService;
    private readonly ILogger<PurchaseService> _logger;

    public PurchaseService(
        IPurchaseRepository purchaseRepository,
        IVehicleRepository vehicleRepository,
        IOtpService otpService,
        ILogger<PurchaseService> logger)
    {
        _purchaseRepository = purchaseRepository;
        _vehicleRepository = vehicleRepository;
        _otpService = otpService;
        _logger = logger;
    }

    public async Task<PurchaseDto> CreatePurchaseRequestAsync(PurchaseRequestDto dto, int customerId)
    {
        // Get user email for OTP validation (we'll need to pass it or get it from context)
        // For now, we'll need to get it from the user repository
        var vehicle = await _vehicleRepository.GetByIdAsync(dto.VehicleId);
        if (vehicle == null)
        {
            throw new KeyNotFoundException("Vehicle not found");
        }

        if (!vehicle.IsAvailable)
        {
            throw new InvalidOperationException("Vehicle is not available for purchase");
        }

        // Note: OTP validation will be done in the controller where we have access to user email
        // This is a design decision - we could also pass email as parameter

        var purchase = new Purchase
        {
            VehicleId = dto.VehicleId,
            CustomerId = customerId,
            PurchasePrice = vehicle.Price,
            Status = "Pending",
            RequestedAt = DateTime.UtcNow
        };

        var createdPurchase = await _purchaseRepository.CreateAsync(purchase);
        _logger.LogInformation("Purchase request created: {PurchaseId} for vehicle {VehicleId} by customer {CustomerId}", 
            createdPurchase.Id, dto.VehicleId, customerId);

        return await MapToDtoAsync(createdPurchase);
    }

    public async Task<IEnumerable<PurchaseDto>> GetCustomerPurchaseHistoryAsync(int customerId)
    {
        var purchases = await _purchaseRepository.GetByCustomerIdAsync(customerId);
        var purchaseDtos = new List<PurchaseDto>();

        foreach (var purchase in purchases)
        {
            purchaseDtos.Add(await MapToDtoAsync(purchase));
        }

        return purchaseDtos;
    }

    public async Task<IEnumerable<PurchaseDto>> GetAllPendingPurchasesAsync()
    {
        var purchases = await _purchaseRepository.GetAllPendingAsync();
        var purchaseDtos = new List<PurchaseDto>();

        foreach (var purchase in purchases)
        {
            purchaseDtos.Add(await MapToDtoAsync(purchase));
        }

        return purchaseDtos;
    }

    public async Task<PurchaseDto> ProcessSaleAsync(int purchaseId)
    {
        var purchase = await _purchaseRepository.GetByIdAsync(purchaseId);
        if (purchase == null)
        {
            throw new KeyNotFoundException("Purchase not found");
        }

        if (purchase.Status != "Pending")
        {
            throw new InvalidOperationException($"Purchase is already {purchase.Status}");
        }

        var vehicle = await _vehicleRepository.GetByIdAsync(purchase.VehicleId);
        if (vehicle == null)
        {
            throw new KeyNotFoundException("Vehicle not found");
        }

        // Mark vehicle as unavailable
        vehicle.IsAvailable = false;
        vehicle.UpdatedAt = DateTime.UtcNow;
        await _vehicleRepository.UpdateAsync(vehicle);

        // Mark purchase as completed
        purchase.Status = "Completed";
        purchase.CompletedAt = DateTime.UtcNow;
        var updatedPurchase = await _purchaseRepository.UpdateAsync(purchase);

        _logger.LogInformation("Sale processed: Purchase {PurchaseId} for vehicle {VehicleId}", purchaseId, purchase.VehicleId);

        return await MapToDtoAsync(updatedPurchase);
    }

    private async Task<PurchaseDto> MapToDtoAsync(Purchase purchase)
    {
        var vehicle = purchase.Vehicle ?? await _vehicleRepository.GetByIdAsync(purchase.VehicleId);
        
        return new PurchaseDto
        {
            Id = purchase.Id,
            VehicleId = purchase.VehicleId,
            Vehicle = vehicle != null ? new VehicleDto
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
            } : null,
            CustomerId = purchase.CustomerId,
            CustomerEmail = purchase.Customer?.Email ?? string.Empty,
            PurchasePrice = purchase.PurchasePrice,
            Status = purchase.Status,
            RequestedAt = purchase.RequestedAt,
            CompletedAt = purchase.CompletedAt
        };
    }
}

