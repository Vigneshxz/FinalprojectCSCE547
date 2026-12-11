
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinorProject3.Web.Models;
using MinorProject3.Web.Services;

namespace MinorProject3.Web.Pages.PlanExercises;

public class IndexModel : PageModel
{
    private readonly FitnessApiClient _api;

    public IndexModel(FitnessApiClient api)
    {
        _api = api;
    }

    public List<TrainingPlanDto> TrainingPlans { get; set; } = new();
    public List<ExerciseDto> Exercises { get; set; } = new();
    public List<PlanExerciseDto> PlanExercises { get; set; } = new();

    [BindProperty]
    public PlanExerciseDto NewPlanExercise { get; set; } = new();

    [BindProperty]
    public int SelectedPlanId { get; set; }

    public async Task OnGetAsync(int planId = 0)
    {
        await LoadDataAsync();

        SelectedPlanId = planId != 0
            ? planId
            : TrainingPlans.FirstOrDefault()?.TrainingPlanId ?? 0;

        await LoadPlanExercisesAsync();
    }

    public async Task<IActionResult> OnPostLoadAsync()
    {
        await LoadDataAsync();
        await LoadPlanExercisesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        await _api.CreatePlanExerciseAsync(NewPlanExercise);
        return RedirectToPage(new { planId = NewPlanExercise.TrainingPlanId });
    }

    public async Task<IActionResult> OnPostUpdateAsync(
        int trainingPlanId,
        int exerciseId,
        int sets,
        int reps,
        int orderNumber)
    {
        var item = new PlanExerciseDto
        {
            TrainingPlanId = trainingPlanId,
            ExerciseId = exerciseId,
            Sets = sets,
            Reps = reps,
            OrderNumber = orderNumber
        };

        await _api.UpdatePlanExerciseAsync(item);

        return RedirectToPage(new { planId = trainingPlanId });
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        int trainingPlanId, int exerciseId)
    {
        await _api.DeletePlanExerciseAsync(trainingPlanId, exerciseId);
        return RedirectToPage(new { planId = trainingPlanId });
    }

    private async Task LoadDataAsync()
    {
        TrainingPlans = await _api.GetTrainingPlansAsync();
        Exercises = await _api.GetExercisesAsync();
    }

    private async Task LoadPlanExercisesAsync()
    {
        PlanExercises = SelectedPlanId == 0
            ? new List<PlanExerciseDto>()
            : await _api.GetPlanExercisesAsync(SelectedPlanId);
    }
}
