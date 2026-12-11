
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.TrainingPlans;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<TrainingPlanDto> TrainingPlans { get; set; } = new();

    public List<ClientDto> Clients { get; set; } = new();

    public List<TrainerDto> Trainers { get; set; } = new();

    public async Task OnGetAsync()
    {
        TrainingPlans = await _api.GetTrainingPlansAsync();
        Clients = await _api.GetClientsAsync();
        Trainers = await _api.GetTrainersAsync();
    }
}
