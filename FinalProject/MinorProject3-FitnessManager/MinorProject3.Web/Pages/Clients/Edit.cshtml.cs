
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Clients;

public class EditModel : PageModel
{
    private readonly FitnessApiClient _api;

    public EditModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public ClientDto Client { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var existingClient = await _api.GetClientAsync(id);

        if (existingClient == null)
            return NotFound();

        Client = existingClient;

        return Page();
    }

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

        await _api.UpdateClientAsync(Client);

        return RedirectToPage("./Index");
    }
}
