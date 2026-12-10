
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Clients;

public class DeleteModel : PageModel
{
    private readonly FitnessApiClient _api;

    public DeleteModel(FitnessApiClient api)
    {
        _api = api;
    }

    public ClientDto Client { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var client = await _api.GetClientAsync(id);

        if (client == null)
            return NotFound();

        Client = client;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await _api.DeleteClientAsync(id);

            return RedirectToPage("./Index");
        }
        catch (InvalidOperationException)
        {
            ErrorMessage =
                "This client has related records. " +
                "Remove or reassign their training plans first.";

            var client = await _api.GetClientAsync(id);

            if (client == null)
                return NotFound();

            Client = client;

            return Page();
        }
    }
}
