
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.TrainingPlans;

public class DeleteModel : PageModel
{
    private readonly FitnessApiClient _api;

    public DeleteModel(FitnessApiClient api)
    {
        _api = api;
    }

    public TrainingPlanDto? Plan { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Plan = await _api.GetTrainingPlanAsync(id);

        if (Plan == null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await _api.DeleteTrainingPlanAsync(id);

        return RedirectToPage("./Index");
    }
}
