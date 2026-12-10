
using MinorProject5.Data.Models;
using MinorProject5.Data.Repositories;

namespace MinorProject5.Business.Services;

public class SettingService
{
    private readonly SettingRepository _repository;

    public SettingService(SettingRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Setting>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Setting?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Setting ID must be positive.");

        return await _repository.GetByIdAsync(id);
    }
}
