using CarDealership.Core.DTOs;
using CarDealership.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;
    private readonly IOtpService _otpService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<PurchasesController> _logger;

    public PurchasesController(
        IPurchaseService purchaseService,
        IOtpService otpService,
        IUserRepository userRepository,
        ILogger<PurchasesController> logger)
    {
        _purchaseService = purchaseService;
        _otpService = otpService;
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// Create a purchase request (Customer only, requires OTP)
    /// </summary>
    /// <param name="dto">Purchase request details including OTP code</param>
    /// <returns>Created purchase request</returns>
    [HttpPost("request")]
    [Authorize(Policy = "CustomerOnly")]
    [ProducesResponseType(typeof(PurchaseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreatePurchaseRequest([FromBody] PurchaseRequestDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get user email for OTP validation
            var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                return Unauthorized(new { Message = "User not found" });
            }

            // Validate OTP for Purchase Request
            var isValidOtp = await _otpService.ValidateOtpAsync(email, dto.OtpCode, "PurchaseRequest");
            if (!isValidOtp)
            {
                return Unauthorized(new { Message = "Invalid or expired OTP code" });
            }

            var purchase = await _purchaseService.CreatePurchaseRequestAsync(dto, user.Id);
            return CreatedAtAction(nameof(GetPurchaseById), new { id = purchase.Id }, purchase);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Vehicle not found for purchase request");
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid purchase request operation");
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating purchase request");
            return StatusCode(500, new { Message = "An error occurred while creating the purchase request" });
        }
    }

    /// <summary>
    /// Get purchase history for the current customer (Customer only)
    /// </summary>
    /// <returns>List of customer's purchases</returns>
    [HttpGet("history")]
    [Authorize(Policy = "CustomerOnly")]
    [ProducesResponseType(typeof(IEnumerable<PurchaseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPurchaseHistory()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var purchases = await _purchaseService.GetCustomerPurchaseHistoryAsync(userId);
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving purchase history");
            return StatusCode(500, new { Message = "An error occurred while retrieving purchase history" });
        }
    }

    /// <summary>
    /// Get purchase by ID (Customer and Admin)
    /// </summary>
    /// <param name="id">Purchase ID</param>
    /// <returns>Purchase details</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "AdminOrCustomer")]
    [ProducesResponseType(typeof(PurchaseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPurchaseById(int id)
    {
        try
        {
            // This would require a GetPurchaseById method in the service
            // For now, we'll get it from history or pending list
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            PurchaseDto? purchase = null;

            if (role == "Customer")
            {
                var purchases = await _purchaseService.GetCustomerPurchaseHistoryAsync(userId);
                purchase = purchases.FirstOrDefault(p => p.Id == id);
            }
            else if (role == "Admin")
            {
                var purchases = await _purchaseService.GetAllPendingPurchasesAsync();
                purchase = purchases.FirstOrDefault(p => p.Id == id);
            }

            if (purchase == null)
            {
                return NotFound(new { Message = "Purchase not found" });
            }

            return Ok(purchase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving purchase {Id}", id);
            return StatusCode(500, new { Message = "An error occurred while retrieving the purchase" });
        }
    }

    /// <summary>
    /// Get all pending purchase requests (Admin only)
    /// </summary>
    /// <returns>List of pending purchases</returns>
    [HttpGet("pending")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(IEnumerable<PurchaseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingPurchases()
    {
        try
        {
            var purchases = await _purchaseService.GetAllPendingPurchasesAsync();
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending purchases");
            return StatusCode(500, new { Message = "An error occurred while retrieving pending purchases" });
        }
    }

    /// <summary>
    /// Process a sale (Admin only)
    /// </summary>
    /// <param name="dto">Sale processing details</param>
    /// <returns>Processed purchase</returns>
    [HttpPost("process")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(PurchaseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessSale([FromBody] ProcessSaleDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var purchase = await _purchaseService.ProcessSaleAsync(dto.PurchaseId);
            return Ok(purchase);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Purchase not found for processing");
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid sale processing operation");
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing sale");
            return StatusCode(500, new { Message = "An error occurred while processing the sale" });
        }
    }
}

