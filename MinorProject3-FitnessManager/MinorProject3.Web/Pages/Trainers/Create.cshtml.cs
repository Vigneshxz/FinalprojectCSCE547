
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Trainers;

public class CreateModel : PageModel
{
    private readonly FitnessApiClient _api;

    public CreateModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public TrainerDto Trainer { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Trainer.FirstName) ||
            string.IsNullOrWhiteSpace(Trainer.LastName) ||
            string.IsNullOrWhiteSpace(Trainer.Email) ||
            string.IsNullOrWhiteSpace(Trainer.Specialty))
        {
            ModelState.AddModelError("", "Please fill in all fields.");
            return Page();
        }

        await _api.CreateTrainerAsync(Trainer);

        return RedirectToPage("./Index");
    }
}
