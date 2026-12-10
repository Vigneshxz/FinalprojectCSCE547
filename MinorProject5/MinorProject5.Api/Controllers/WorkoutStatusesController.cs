
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Business.Services;
using MinorProject5.Data.Models;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutStatusesController : ControllerBase
{
    private readonly WorkoutStatusService _service;

    public WorkoutStatusesController(WorkoutStatusService service)
    {
        _service = service;
    }

    // GET ALL WORKOUT STATUSES
    [HttpGet]
    public async Task<ActionResult<List<WorkoutStatus>>> GetAll()
    {
        var statuses = await _service.GetAllAsync();
        return Ok(statuses);
    }

    // GET ONE WORKOUT STATUS
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutStatus>> GetById(int id)
    {
        try
        {
            var status = await _service.GetByIdAsync(id);

            if (status == null)
                return NotFound();

            return Ok(status);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
