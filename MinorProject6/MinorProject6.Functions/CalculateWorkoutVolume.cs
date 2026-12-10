
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace MinorProject6.Functions;

public class CalculateWorkoutVolume
{
    private readonly ILogger<CalculateWorkoutVolume> _logger;

    public CalculateWorkoutVolume(ILogger<CalculateWorkoutVolume> logger)
    {
        _logger = logger;
    }

    [Function("CalculateWorkoutVolume")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        _logger.LogInformation("CalculateWorkoutVolume function triggered.");

        string? setsText = req.Query["sets"];
        string? repsText = req.Query["reps"];
        string? weightText = req.Query["weightKg"];

        if (!int.TryParse(setsText, out int sets) ||
            !int.TryParse(repsText, out int reps) ||
            !double.TryParse(
                weightText,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double weightKg))
        {
            return new BadRequestObjectResult(
                "Please provide valid sets, reps, and weightKg values.");
        }

        if (sets <= 0 || reps <= 0 ||
            !double.IsFinite(weightKg) || weightKg <= 0)
        {
            return new BadRequestObjectResult(
                "Sets, reps, and weight must be positive numbers.");
        }

        double totalVolume = sets * (double)reps * weightKg;

        if (!double.IsFinite(totalVolume))
        {
            return new BadRequestObjectResult(
                "Calculated workout volume is invalid.");
        }

        return new OkObjectResult(new
        {
            Sets = sets,
            Reps = reps,
            WeightKg = weightKg,
            TotalVolumeKg = Math.Round(totalVolume, 2)
        });
    }
}
