
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Trainers;

public class EditModel : PageModel
{
    private readonly FitnessApiClient _api;

    public EditModel(FitnessApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public TrainerDto Trainer { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var trainer = await _api.GetTrainerAsync(id);

        if (trainer == null)
            return NotFound();

        Trainer = trainer;

        return Page();
    }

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

        await _api.UpdateTrainerAsync(Trainer);

        return RedirectToPage("./Index");
    }
}
