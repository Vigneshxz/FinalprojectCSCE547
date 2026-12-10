
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Business.Services;
using MinorProject5.Data.Models;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutLogsController : ControllerBase
{
    private readonly WorkoutLogService _service;

    public WorkoutLogsController(WorkoutLogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkoutLog>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutLog>> GetById(int id)
    {
        try
        {
            var log = await _service.GetByIdAsync(id);

            if (log == null)
                return NotFound();

            return Ok(log);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult> Add(WorkoutLog log)
    {
        try
        {
            var id = await _service.AddAsync(log);

            return Ok(new
            {
                workoutLogId = id,
                message = "Workout log added successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, WorkoutLog log)
    {
        if (id != log.WorkoutLogId)
            return BadRequest("The ID in the URL does not match the workout log ID.");

        try
        {
            bool updated = await _service.UpdateAsync(log);

            if (!updated)
                return NotFound();

            return Ok("Workout log updated successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return Ok("Workout log deleted successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
