
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace MinorProject6.Functions;

public class CalculateBMI
{
    private readonly ILogger<CalculateBMI> _logger;

    public CalculateBMI(ILogger<CalculateBMI> logger)
    {
        _logger = logger;
    }

    [Function("CalculateBMI")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        _logger.LogInformation("CalculateBMI function triggered.");

        string? weightText = req.Query["weightKg"];
        string? heightText = req.Query["heightM"];

        if (!double.TryParse(weightText, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double weightKg) ||
            !double.TryParse(heightText, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double heightM))
        {
            return new BadRequestObjectResult(
                "Please provide valid weightKg and heightM values.");
        }

        if (!double.IsFinite(weightKg) || !double.IsFinite(heightM) ||
            weightKg <= 0 || heightM <= 0)
        {
            return new BadRequestObjectResult(
                "Weight and height must be positive, finite numbers.");
        }

        double bmi = weightKg / (heightM * heightM);

        if (!double.IsFinite(bmi))
        {
            return new BadRequestObjectResult(
                "The measurements produce an invalid BMI.");
        }

        return new OkObjectResult(new
        {
            WeightKg = weightKg,
            HeightM = heightM,
            BMI = Math.Round(bmi, 2)
        });
    }
}
