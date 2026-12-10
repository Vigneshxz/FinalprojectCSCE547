
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Trainers;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<TrainerDto> Trainers { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string SearchTerm { get; set; } = "";

    public async Task OnGetAsync()
    {
        Trainers = await _api.GetTrainersAsync();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            Trainers = Trainers
                .Where(t =>
                    t.FirstName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    t.LastName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    t.Specialty.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
