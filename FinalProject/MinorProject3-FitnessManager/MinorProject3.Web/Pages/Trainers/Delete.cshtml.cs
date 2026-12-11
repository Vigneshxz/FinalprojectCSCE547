
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.Trainers;

public class DeleteModel : PageModel
{
    private readonly FitnessApiClient _api;

    public DeleteModel(FitnessApiClient api)
    {
        _api = api;
    }

    public TrainerDto Trainer { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var trainer = await _api.GetTrainerAsync(id);

        if (trainer == null)
            return NotFound();

        Trainer = trainer;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await _api.DeleteTrainerAsync(id);

            return RedirectToPage("./Index");
        }
        catch (InvalidOperationException)
        {
            ErrorMessage =
                "This trainer has assigned training plans. " +
                "Remove or reassign those plans first.";

            var trainer = await _api.GetTrainerAsync(id);

            if (trainer == null)
                return NotFound();

            Trainer = trainer;

            return Page();
        }
    }
}
