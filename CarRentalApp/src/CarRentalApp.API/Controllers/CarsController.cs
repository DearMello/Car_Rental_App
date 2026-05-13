using CarRentalApp.Application.DTOs;
using CarRentalApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _service;

    public CarsController(ICarService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable() => Ok(await _service.GetAvailableAsync());

    [HttpGet("branch/{branchId:int}")]
    public async Task<IActionResult> GetByBranch(int branchId)
        => Ok(await _service.GetByBranchAsync(branchId));

    [HttpGet("available-for-dates")]
    public async Task<IActionResult> GetAvailableForDates([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        => Ok(await _service.GetAvailableForDatesAsync(startDate, endDate));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCarDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCarDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}
