
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.TrainingPlans;

public class EditModel : PageModel
{
    private readonly FitnessApiClient _api;

    public EditModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<ClientDto> Clients { get; set; } = new();

    public List<TrainerDto> Trainers { get; set; } = new();

    [BindProperty]
    public TrainingPlanDto Plan { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var plan = await _api.GetTrainingPlanAsync(id);

        if (plan == null)
            return NotFound();

        Plan = plan;

        Clients = await _api.GetClientsAsync();
        Trainers = await _api.GetTrainersAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _api.UpdateTrainingPlanAsync(Plan);

        return RedirectToPage("./Index");
    }
}
