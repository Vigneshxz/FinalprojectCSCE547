
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Business.Services;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/fitness")]
public class FitnessCalculationsController : ControllerBase
{
    private readonly AzureFitnessService _fitnessService;

    public FitnessCalculationsController(
        AzureFitnessService fitnessService)
    {
        _fitnessService = fitnessService;
    }

    [HttpGet("bmi")]
    public async Task<IActionResult> CalculateBMI(
        [FromQuery] double weightKg,
        [FromQuery] double heightM)
    {
        if (!double.IsFinite(weightKg) ||
            !double.IsFinite(heightM) ||
            weightKg <= 0 || heightM <= 0)
        {
            return BadRequest("Weight and height must be positive, finite numbers.");
        }

        try
        {
            string result = await _fitnessService.CalculateBMIAsync(
                weightKg, heightM);

            return Content(result, "application/json");
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, "Unable to contact the BMI function.");
        }
    }

    [HttpGet("volume")]
    public async Task<IActionResult> CalculateWorkoutVolume(
        [FromQuery] int sets,
        [FromQuery] int reps,
        [FromQuery] double weightKg)
    {
        if (sets <= 0 || reps <= 0 ||
            !double.IsFinite(weightKg) || weightKg <= 0)
        {
            return BadRequest("Sets, reps, and weight must be positive.");
        }

        try
        {
            string result =
                await _fitnessService.CalculateWorkoutVolumeAsync(
                    sets, reps, weightKg);

            return Content(result, "application/json");
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, "Unable to contact the workout volume function.");
        }
    }
}
