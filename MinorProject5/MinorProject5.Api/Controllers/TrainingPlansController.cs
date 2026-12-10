
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Api.Models;
using MinorProject5.Business.Services;
using MinorProject5.Data.Models;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingPlansController : ControllerBase
{
    private readonly TrainingPlanService _service;

    public TrainingPlansController(TrainingPlanService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TrainingPlanResponse>>> GetAll()
    {
        var plans = await _service.GetAllAsync();

        var response = plans.Select(plan => new TrainingPlanResponse
        {
            TrainingPlanId = plan.TrainingPlanId,
            PlanName = plan.PlanName,
            ClientId = plan.ClientId,
            TrainerId = plan.TrainerId,
            StartDate = plan.StartDate,
            DurationWeeks = plan.DurationWeeks
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainingPlanResponse>> GetById(int id)
    {
        var plan = await _service.GetByIdAsync(id);

        if (plan == null)
        {
            return NotFound();
        }

        var response = new TrainingPlanResponse
        {
            TrainingPlanId = plan.TrainingPlanId,
            PlanName = plan.PlanName,
            ClientId = plan.ClientId,
            TrainerId = plan.TrainerId,
            StartDate = plan.StartDate,
            DurationWeeks = plan.DurationWeeks
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult> Create(TrainingPlanCreateRequest request)
    {
        try
        {
            var plan = new TrainingPlan
            {
                PlanName = request.PlanName,
                ClientId = request.ClientId,
                TrainerId = request.TrainerId,
                StartDate = request.StartDate,
                DurationWeeks = request.DurationWeeks
            };

            int newId = await _service.CreateAsync(plan);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newId },
                new { trainingPlanId = newId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:int}")]
    public async Task<ActionResult> Update(
        int id, TrainingPlanUpdateRequest request)
    {
        try
        {
            var plan = new TrainingPlan
            {
                TrainingPlanId = id,
                PlanName = request.PlanName,
                ClientId = request.ClientId,
                TrainerId = request.TrainerId,
                StartDate = request.StartDate,
                DurationWeeks = request.DurationWeeks
            };

            bool updated = await _service.UpdateAsync(plan);

            if (!updated)
            {
                return NotFound();
            }

            return Ok("Training plan updated successfully.");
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
            {
                return NotFound();
            }

            return Ok("Training plan deleted successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
