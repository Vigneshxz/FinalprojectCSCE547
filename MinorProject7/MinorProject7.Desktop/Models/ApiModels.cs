using System;
namespace MinorProject7.Desktop.Models;

public class ClientDto
{
    public int ClientId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
}

public class TrainerDto
{
    public int TrainerId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Specialty { get; set; } = "";
}

public class ExerciseDto
{
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = "";
    public string MuscleGroup { get; set; } = "";
    public string Equipment { get; set; } = "";
    public string Difficulty { get; set; } = "";
}

public class WorkoutLogDto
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

public class WorkoutStatusDto
{
    public int WorkoutStatusId { get; set; }
    public string StatusName { get; set; } = "";
}

public class TrainingPlanDto
{
    public int TrainingPlanId { get; set; }
    public string PlanName { get; set; } = "";
    public int ClientId { get; set; }
    public int TrainerId { get; set; }
    public DateTime StartDate { get; set; }
    public int DurationWeeks { get; set; }
}
public class PlanExerciseDto
{
    public int TrainingPlanId { get; set; }
    public int ExerciseId { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public int OrderNumber { get; set; }
}
public class SettingDto
{
    public int SettingId { get; set; }
    public string SettingKey { get; set; } = "";
    public string SettingValue { get; set; } = "";
}