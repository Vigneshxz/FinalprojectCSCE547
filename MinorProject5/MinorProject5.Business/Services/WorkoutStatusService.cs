
using MinorProject5.Data.Models;
using MinorProject5.Data.Repositories;

namespace MinorProject5.Business.Services;

public class WorkoutStatusService
{
    private readonly WorkoutStatusRepository _repository;

    public WorkoutStatusService(WorkoutStatusRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<WorkoutStatus>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<WorkoutStatus?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Workout status ID must be positive.");

        return await _repository.GetByIdAsync(id);
    }
}
