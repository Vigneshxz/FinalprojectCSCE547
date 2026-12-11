
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.WorkoutLogs;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<WorkoutLogDto> WorkoutLogs { get; set; } = new();

    public List<ClientDto> Clients { get; set; } = new();

    public List<ExerciseDto> Exercises { get; set; } = new();

    public List<WorkoutStatusDto> WorkoutStatuses { get; set; } = new();

    public async Task OnGetAsync()
    {
        WorkoutLogs = await _api.GetWorkoutLogsAsync();
        Clients = await _api.GetClientsAsync();
        Exercises = await _api.GetExercisesAsync();
        WorkoutStatuses = await _api.GetWorkoutStatusesAsync();
    }
}
