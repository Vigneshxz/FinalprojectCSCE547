
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<ClientDto> Clients { get; set; } = new();

    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public async Task OnGetAsync(string? firstName, string? lastName)
    {
        FirstName = firstName;
        LastName = lastName;

        Clients = await _api.GetClientsAsync();

        if (!string.IsNullOrWhiteSpace(FirstName))
        {
            Clients = Clients
                .Where(c => c.FirstName.Contains(
                    FirstName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(LastName))
        {
            Clients = Clients
                .Where(c => c.LastName.Contains(
                    LastName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
