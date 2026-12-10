
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.WorkoutLogs;

public class EditModel : PageModel
{
    private readonly FitnessApiClient _api;

    public EditModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public WorkoutLogDto WorkoutLog { get; set; } = new();

    public List<ClientDto> Clients { get; set; } = new();
    public List<ExerciseDto> Exercises { get; set; } = new();
    public List<WorkoutStatusDto> WorkoutStatuses { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var log = await _api.GetWorkoutLogAsync(id);

        if (log == null)
            return NotFound();

        WorkoutLog = log;

        await LoadDropdownsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (WorkoutLog.ClientId <= 0 ||
            WorkoutLog.ExerciseId <= 0 ||
            WorkoutLog.WorkoutStatusId <= 0 ||
            WorkoutLog.Sets <= 0 ||
            WorkoutLog.Reps <= 0 ||
            WorkoutLog.WeightKg < 0 ||
            WorkoutLog.WorkoutDate == default)
        {
            ModelState.AddModelError("", "Please enter valid workout information.");
            await LoadDropdownsAsync();
            return Page();
        }

        await _api.UpdateWorkoutLogAsync(WorkoutLog);

        return RedirectToPage("./Index");
    }

    private async Task LoadDropdownsAsync()
    {
        Clients = await _api.GetClientsAsync();
        Exercises = await _api.GetExercisesAsync();
        WorkoutStatuses = await _api.GetWorkoutStatusesAsync();
    }
}
