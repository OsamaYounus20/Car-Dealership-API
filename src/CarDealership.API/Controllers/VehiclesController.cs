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
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly ILogger<VehiclesController> _logger;

    public VehiclesController(IVehicleService vehicleService, ILogger<VehiclesController> logger)
    {
        _vehicleService = vehicleService;
        _logger = logger;
    }

    /// <summary>
    /// Get all vehicles with optional filtering (Customer and Admin)
    /// </summary>
    /// <param name="make">Filter by make</param>
    /// <param name="model">Filter by model</param>
    /// <param name="minYear">Minimum year</param>
    /// <param name="maxYear">Maximum year</param>
    /// <param name="minPrice">Minimum price</param>
    /// <param name="maxPrice">Maximum price</param>
    /// <param name="color">Filter by color</param>
    /// <param name="isAvailable">Filter by availability</param>
    /// <returns>List of vehicles</returns>
    [HttpGet]
    [Authorize(Policy = "AdminOrCustomer")]
    [ProducesResponseType(typeof(IEnumerable<VehicleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllVehicles(
        [FromQuery] string? make,
        [FromQuery] string? model,
        [FromQuery] int? minYear,
        [FromQuery] int? maxYear,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? color,
        [FromQuery] bool? isAvailable)
    {
        try
        {
            var filter = new VehicleFilterDto
            {
                Make = make,
                Model = model,
                MinYear = minYear,
                MaxYear = maxYear,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Color = color,
                IsAvailable = isAvailable
            };

            var vehicles = await _vehicleService.GetAllVehiclesAsync(filter);
            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving vehicles");
            return StatusCode(500, new { Message = "An error occurred while retrieving vehicles" });
        }
    }

    /// <summary>
    /// Get vehicle by ID (Customer and Admin)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <returns>Vehicle details</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "AdminOrCustomer")]
    [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVehicleById(int id)
    {
        try
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            if (vehicle == null)
            {
                return NotFound(new { Message = "Vehicle not found" });
            }

            return Ok(vehicle);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving vehicle {Id}", id);
            return StatusCode(500, new { Message = "An error occurred while retrieving the vehicle" });
        }
    }

    /// <summary>
    /// Add a new vehicle (Admin only)
    /// </summary>
    /// <param name="dto">Vehicle details</param>
    /// <returns>Created vehicle</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehicle = await _vehicleService.CreateVehicleAsync(dto);
            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.Id }, vehicle);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating vehicle");
            return StatusCode(500, new { Message = "An error occurred while creating the vehicle" });
        }
    }

    /// <summary>
    /// Update an existing vehicle (Admin only, requires OTP)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <param name="dto">Updated vehicle details including OTP code</param>
    /// <returns>Updated vehicle</returns>
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateVehicle(int id, [FromBody] UpdateVehicleDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            var vehicle = await _vehicleService.UpdateVehicleAsync(id, dto, email);
            
            if (vehicle == null)
            {
                return NotFound(new { Message = "Vehicle not found" });
            }

            return Ok(vehicle);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized vehicle update attempt");
            return Unauthorized(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating vehicle {Id}", id);
            return StatusCode(500, new { Message = "An error occurred while updating the vehicle" });
        }
    }

    /// <summary>
    /// Delete a vehicle (Admin only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVehicle(int id)
    {
        try
        {
            var result = await _vehicleService.DeleteVehicleAsync(id);
            if (!result)
            {
                return NotFound(new { Message = "Vehicle not found" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting vehicle {Id}", id);
            return StatusCode(500, new { Message = "An error occurred while deleting the vehicle" });
        }
    }
}

