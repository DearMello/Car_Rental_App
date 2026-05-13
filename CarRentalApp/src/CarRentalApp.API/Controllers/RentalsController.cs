using CarRentalApp.Application.DTOs;
using CarRentalApp.Application.Interfaces;
using CarRentalApp.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _service;

    public RentalsController(IRentalService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive() => Ok(await _service.GetActiveRentalsAsync());

    [HttpGet("customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomer(int customerId)
        => Ok(await _service.GetByCustomerIdAsync(customerId));

    [HttpGet("car/{carId:int}")]
    public async Task<IActionResult> GetByCar(int carId)
        => Ok(await _service.GetByCarIdAsync(carId));

    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(RentalStatus status)
        => Ok(await _service.GetByStatusAsync(status));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRentalDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/return")]
    public async Task<IActionResult> ReturnCar(int id, [FromBody] ReturnCarDto dto)
    {
        try
        {
            var result = await _service.ReturnCarAsync(id, dto);
            return result is null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var success = await _service.CancelAsync(id);
            return success ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("payments")]
    public async Task<IActionResult> ProcessPayment([FromBody] CreatePaymentDto dto)
    {
        try
        {
            var result = await _service.ProcessPaymentAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
