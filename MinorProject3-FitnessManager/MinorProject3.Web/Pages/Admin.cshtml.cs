
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages;

public class AdminModel : PageModel
{
    private readonly FitnessApiClient _api;

    public int TotalClients { get; set; }
    public int TotalTrainers { get; set; }
    public int TotalExercises { get; set; }

    public AdminModel(FitnessApiClient api)
    {
        _api = api;
    }

    public async Task OnGetAsync()
    {
        var clients = await _api.GetClientsAsync();
        var trainers = await _api.GetTrainersAsync();
        var exercises = await _api.GetExercisesAsync();

        TotalClients = clients.Count;
        TotalTrainers = trainers.Count;
        TotalExercises = exercises.Count;
    }
}
