
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.TrainingPlans;

public class CreateModel : PageModel
{
    private readonly FitnessApiClient _api;

    public CreateModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<ClientDto> Clients { get; set; } = new();

    public List<TrainerDto> Trainers { get; set; } = new();

    [BindProperty]
    public TrainingPlanDto Plan { get; set; } = new();

    public async Task OnGetAsync()
    {
        Clients = await _api.GetClientsAsync();
        Trainers = await _api.GetTrainersAsync();

        Plan.StartDate = DateTime.Today;
        Plan.DurationWeeks = 8;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _api.CreateTrainingPlanAsync(Plan);

        return RedirectToPage("./Index");
    }
}
