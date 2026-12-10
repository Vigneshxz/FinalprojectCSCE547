
using MinorProject5.Data.Models;
using MinorProject5.Data.Repositories;

namespace MinorProject5.Business.Services;

public class WorkoutLogService
{
    private readonly WorkoutLogRepository _repository;

    public WorkoutLogService(WorkoutLogRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<WorkoutLog>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<WorkoutLog?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Workout log ID must be positive.");

        return await _repository.GetByIdAsync(id);
    }

    public async Task<int> AddAsync(WorkoutLog log)
    {
        ValidateWorkoutLog(log);
        return await _repository.InsertAsync(log);
    }

    public async Task<bool> UpdateAsync(WorkoutLog log)
    {
        if (log.WorkoutLogId <= 0)
            throw new ArgumentException("Workout log ID must be positive.");

        ValidateWorkoutLog(log);
        return await _repository.UpdateAsync(log);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Workout log ID must be positive.");

        return await _repository.DeleteAsync(id);
    }

    private static void ValidateWorkoutLog(WorkoutLog log)
    {
        if (log.ClientId <= 0 || log.ExerciseId <= 0 ||
            log.WorkoutStatusId <= 0)
            throw new ArgumentException("Client, exercise, and status IDs must be positive.");

        if (log.Sets <= 0 || log.Reps <= 0)
            throw new ArgumentException("Sets and reps must be greater than zero.");

        if (log.WeightKg < 0)
            throw new ArgumentException("Weight cannot be negative.");

        if (log.WorkoutDate == default)
            throw new ArgumentException("A valid workout date is required.");
    }
}
