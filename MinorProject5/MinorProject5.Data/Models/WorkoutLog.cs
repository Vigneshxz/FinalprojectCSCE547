
namespace MinorProject5.Data.Models;

public class WorkoutLog
{
    public int WorkoutLogId { get; set; }
    public int ClientId { get; set; }
    public int ExerciseId { get; set; }
    public int WorkoutStatusId { get; set; }
    public DateTime WorkoutDate { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal WeightKg { get; set; }
    public string? Notes { get; set; }
}
