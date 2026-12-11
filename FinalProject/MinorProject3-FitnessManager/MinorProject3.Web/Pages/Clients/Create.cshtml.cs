
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Clients;

public class CreateModel : PageModel
{
    private readonly FitnessApiClient _api;

    public CreateModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public ClientDto Client { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Client.FirstName) ||
            string.IsNullOrWhiteSpace(Client.LastName) ||
            string.IsNullOrWhiteSpace(Client.Email))
        {
            ModelState.AddModelError(
                "",
                "Please fill in all required fields."
            );

            return Page();
        }

        await _api.CreateClientAsync(Client);

        return RedirectToPage("./Index");
    }
}
