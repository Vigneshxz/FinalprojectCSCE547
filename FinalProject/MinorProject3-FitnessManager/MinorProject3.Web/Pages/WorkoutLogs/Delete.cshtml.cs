
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.WorkoutLogs;

public class DeleteModel : PageModel
{
    private readonly FitnessApiClient _api;

    public DeleteModel(FitnessApiClient api)
    {
        _api = api;
    }

    public WorkoutLogDto WorkoutLog { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var log = await _api.GetWorkoutLogAsync(id);

        if (log == null)
            return NotFound();

        WorkoutLog = log;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await _api.DeleteWorkoutLogAsync(id);

        return RedirectToPage("./Index");
    }
}
