
namespace MinorProject5.Data.Models;

public class PlanExercise
{
    public int TrainingPlanId { get; set; }

    public int ExerciseId { get; set; }

    public string ExerciseName { get; set; } = string.Empty;

    public int Sets { get; set; }

    public int Reps { get; set; }

    public int OrderNumber { get; set; }
}
