
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Exercises;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<ExerciseDto> Exercises { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string SearchTerm { get; set; } = "";

    public async Task OnGetAsync()
    {
        Exercises = await _api.GetExercisesAsync();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            Exercises = Exercises
                .Where(e =>
                    e.ExerciseName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    e.MuscleGroup.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    e.Equipment.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
