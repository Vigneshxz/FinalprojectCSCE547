
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Business.Services;
using MinorProject5.Data.Models;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanExercisesController : ControllerBase
{
    private readonly PlanExerciseService _service;

    public PlanExercisesController(PlanExerciseService service)
    {
        _service = service;
    }

    // GET: api/planexercises/1
    [HttpGet("{planId:int}")]
    public async Task<ActionResult<List<PlanExercise>>> GetByPlanId(int planId)
    {
        try
        {
            var exercises = await _service.GetByPlanIdAsync(planId);
            return Ok(exercises);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // POST: api/planexercises
    [HttpPost]
    public async Task<ActionResult> Add(PlanExercise planExercise)
    {
        try
        {
            bool added = await _service.AddAsync(planExercise);

            if (!added)
            {
                return BadRequest("Exercise could not be added.");
            }

            return Ok("Exercise added to training plan successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // POST: api/planexercises/update
    [HttpPost("update")]
    public async Task<ActionResult> Update(PlanExercise planExercise)
    {
        try
        {
            bool updated = await _service.UpdateAsync(planExercise);

            if (!updated)
            {
                return NotFound();
            }

            return Ok("Plan exercise updated successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/planexercises/1/2
    [HttpDelete("{planId:int}/{exerciseId:int}")]
    public async Task<ActionResult> Remove(int planId, int exerciseId)
    {
        try
        {
            bool removed = await _service.RemoveAsync(planId, exerciseId);

            if (!removed)
            {
                return NotFound();
            }

            return Ok("Exercise removed from training plan successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
