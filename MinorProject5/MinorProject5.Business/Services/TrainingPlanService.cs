
using MinorProject5.Data.Models;
using MinorProject5.Data.Repositories;

namespace MinorProject5.Business.Services;

public class TrainingPlanService
{
    private readonly TrainingPlanRepository _repository;

    public TrainingPlanService(TrainingPlanRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TrainingPlan>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TrainingPlan?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    private static void ValidateTrainingPlan(TrainingPlan plan)
    {
        if (string.IsNullOrWhiteSpace(plan.PlanName))
        {
            throw new ArgumentException("Plan name is required.");
        }

        if (plan.ClientId <= 0)
        {
            throw new ArgumentException("A valid client is required.");
        }

        if (plan.TrainerId <= 0)
        {
            throw new ArgumentException("A valid trainer is required.");
        }

        if (plan.DurationWeeks <= 0)
        {
            throw new ArgumentException(
                "Duration must be greater than zero.");
        }
    }

    public async Task<int> CreateAsync(TrainingPlan plan)
    {
        ValidateTrainingPlan(plan);
        return await _repository.InsertAsync(plan);
    }

    public async Task<bool> UpdateAsync(TrainingPlan plan)
    {
        ValidateTrainingPlan(plan);
        return await _repository.UpdateAsync(plan);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "Training Plan ID must be positive.");
        }

        return await _repository.DeleteAsync(id);
    }
}
