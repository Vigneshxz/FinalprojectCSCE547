
using MinorProject5.Data.Models;
using MinorProject5.Data.Repositories;

namespace MinorProject5.Business.Services;

public class PlanExerciseService
{
    private readonly PlanExerciseRepository _repository;

    public PlanExerciseService(PlanExerciseRepository repository)
    {
        _repository = repository;
    }

    // GET EXERCISES FOR A PLAN
    public async Task<List<PlanExercise>> GetByPlanIdAsync(int planId)
    {
        if (planId <= 0)
        {
            throw new ArgumentException("Training plan ID must be positive.");
        }

        return await _repository.GetByPlanIdAsync(planId);
    }

    // ADD EXERCISE TO PLAN
    public async Task<bool> AddAsync(PlanExercise planExercise)
    {
        ValidatePlanExercise(planExercise);

        return await _repository.InsertAsync(planExercise);
    }

    // UPDATE EXERCISE IN PLAN
    public async Task<bool> UpdateAsync(PlanExercise planExercise)
    {
        ValidatePlanExercise(planExercise);

        return await _repository.UpdateAsync(planExercise);
    }

    // REMOVE EXERCISE FROM PLAN
    public async Task<bool> RemoveAsync(int planId, int exerciseId)
    {
        if (planId <= 0 || exerciseId <= 0)
        {
            throw new ArgumentException(
                "Training plan ID and exercise ID must be positive.");
        }

        return await _repository.DeleteAsync(planId, exerciseId);
    }

    private static void ValidatePlanExercise(PlanExercise planExercise)
    {
        if (planExercise.TrainingPlanId <= 0 ||
            planExercise.ExerciseId <= 0)
        {
            throw new ArgumentException(
                "Training plan ID and exercise ID must be positive.");
        }

        if (planExercise.Sets <= 0 || planExercise.Reps <= 0)
        {
            throw new ArgumentException(
                "Sets and reps must be greater than zero.");
        }

        if (planExercise.OrderNumber <= 0)
        {
            throw new ArgumentException(
                "Exercise order must be greater than zero.");
        }
    }
}
