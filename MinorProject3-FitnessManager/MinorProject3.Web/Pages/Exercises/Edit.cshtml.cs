
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Exercises;

public class EditModel : PageModel
{
    private readonly FitnessApiClient _api;

    public EditModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public ExerciseDto Exercise { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var exercise = await _api.GetExerciseAsync(id);

        if (exercise == null)
            return NotFound();

        Exercise = exercise;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Exercise.ExerciseName) ||
            string.IsNullOrWhiteSpace(Exercise.MuscleGroup) ||
            string.IsNullOrWhiteSpace(Exercise.Equipment) ||
            string.IsNullOrWhiteSpace(Exercise.Difficulty))
        {
            ModelState.AddModelError("", "Please fill in all fields.");
            return Page();
        }

        await _api.UpdateExerciseAsync(Exercise);

        return RedirectToPage("./Index");
    }
}
