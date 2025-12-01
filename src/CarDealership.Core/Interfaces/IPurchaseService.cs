using CarDealership.Core.DTOs;

namespace CarDealership.Core.Interfaces;

public interface IPurchaseService
{
    Task<PurchaseDto> CreatePurchaseRequestAsync(PurchaseRequestDto dto, int customerId);
    Task<IEnumerable<PurchaseDto>> GetCustomerPurchaseHistoryAsync(int customerId);
    Task<IEnumerable<PurchaseDto>> GetAllPendingPurchasesAsync();
    Task<PurchaseDto> ProcessSaleAsync(int purchaseId);
}

