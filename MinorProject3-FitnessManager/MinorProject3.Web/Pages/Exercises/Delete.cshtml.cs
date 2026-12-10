
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Exercises;

public class DeleteModel : PageModel
{
    private readonly FitnessApiClient _api;

    public DeleteModel(FitnessApiClient api)
    {
        _api = api;
    }

    public ExerciseDto Exercise { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var exercise = await _api.GetExerciseAsync(id);

        if (exercise == null)
            return NotFound();

        Exercise = exercise;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await _api.DeleteExerciseAsync(id);

            return RedirectToPage("./Index");
        }
        catch (InvalidOperationException)
        {
            ErrorMessage =
                "This exercise has related records and cannot be deleted.";

            var exercise = await _api.GetExerciseAsync(id);

            if (exercise == null)
                return NotFound();

            Exercise = exercise;

            return Page();
        }
    }
}
