using CarDealership.Core.DTOs;
using CarDealership.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OtpController : ControllerBase
{
    private readonly IOtpService _otpService;
    private readonly ILogger<OtpController> _logger;

    public OtpController(IOtpService otpService, ILogger<OtpController> logger)
    {
        _otpService = otpService;
        _logger = logger;
    }

    /// <summary>
    /// Request an OTP code for authentication purposes
    /// </summary>
    /// <param name="request">OTP request containing email and purpose</param>
    /// <returns>Success message</returns>
    [HttpPost("request")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestOtp([FromBody] OtpRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate purpose
            var validPurposes = new[] { "Login", "Register", "PurchaseRequest", "UpdateVehicle" };
            if (!validPurposes.Contains(request.Purpose))
            {
                return BadRequest(new { Message = "Invalid purpose. Must be one of: Login, Register, PurchaseRequest, UpdateVehicle" });
            }

            await _otpService.GenerateOtpAsync(request.Email, request.Purpose);
            
            return Ok(new { Message = "OTP code has been generated and sent (simulated). Check console output for the code." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating OTP for {Email}", request.Email);
            return StatusCode(500, new { Message = "An error occurred while generating OTP" });
        }
    }
}

