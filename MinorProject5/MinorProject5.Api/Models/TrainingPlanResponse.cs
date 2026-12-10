
namespace MinorProject5.Api.Models;

public class TrainingPlanResponse
{
    public int TrainingPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public int TrainerId { get; set; }
    public DateTime StartDate { get; set; }
    public int DurationWeeks { get; set; }
}
