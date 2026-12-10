using System.Linq;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinorProject7.Desktop.Models;
using MinorProject7.Desktop.Services;

namespace MinorProject7.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly FitnessApiClient _api;

    public MainViewModel(FitnessApiClient api)
    {
        _api = api;
        _ = LoadDashboardAsync();
    }

    // Dashboard
    [ObservableProperty] private string clientCount = "—";
    [ObservableProperty] private string trainerCount = "—";
    [ObservableProperty] private string exerciseCount = "—";
    [ObservableProperty] private string databaseStatus = "Checking connection...";
    [ObservableProperty] private string currentPage = "Dashboard";

    // Page visibility
    [ObservableProperty] private bool isDashboardVisible = true;
    [ObservableProperty] private bool isClientsVisible;
    [ObservableProperty] private bool isTrainersVisible;
    [ObservableProperty] private bool isExercisesVisible;
    [ObservableProperty] private bool isWorkoutLogsVisible;
    [ObservableProperty] private bool isTrainingPlansVisible;
    [ObservableProperty] private bool isSettingsVisible;
    [ObservableProperty] private ObservableCollection<SettingDto> settings = new();
    [ObservableProperty] private string settingsMessage = "";

    // Client properties
    [ObservableProperty] private ObservableCollection<ClientDto> clients = new();
    [ObservableProperty] private ClientDto? selectedClient;
    [ObservableProperty] private string firstName = "";
    [ObservableProperty] private string lastName = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string phone = "";
    [ObservableProperty] private string message = "";

    // Trainer properties
    [ObservableProperty] private ObservableCollection<TrainerDto> trainers = new();
    [ObservableProperty] private TrainerDto? selectedTrainer;
    [ObservableProperty] private string trainerFirstName = "";
    [ObservableProperty] private string trainerLastName = "";
    [ObservableProperty] private string trainerEmail = "";
    [ObservableProperty] private string trainerSpecialty = "";
    [ObservableProperty] private string trainerMessage = "";

    // Exercise properties
    [ObservableProperty] private ObservableCollection<ExerciseDto> exercises = new();
    [ObservableProperty] private ExerciseDto? selectedExercise;
    [ObservableProperty] private string exerciseName = "";
    [ObservableProperty] private string muscleGroup = "";
    [ObservableProperty] private string equipment = "";
    [ObservableProperty] private string difficulty = "";
    [ObservableProperty] private string exerciseMessage = "";

    // Workout Log properties
    [ObservableProperty] private ObservableCollection<WorkoutLogDto> workoutLogs = new();
    [ObservableProperty] private WorkoutLogDto? selectedWorkoutLog;
    [ObservableProperty] private ObservableCollection<ClientDto> workoutLogClients = new();
    [ObservableProperty] private ObservableCollection<ExerciseDto> workoutLogExercises = new();
    [ObservableProperty] private ObservableCollection<WorkoutStatusDto> workoutStatuses = new();
    [ObservableProperty] private ClientDto? selectedWorkoutLogClient;
    [ObservableProperty] private ExerciseDto? selectedWorkoutLogExercise;
    [ObservableProperty] private WorkoutStatusDto? selectedWorkoutStatus;
    [ObservableProperty] private string workoutLogDate = DateTime.Today.ToString("yyyy-MM-dd");
    [ObservableProperty] private string workoutLogSets = "3";
    [ObservableProperty] private string workoutLogReps = "10";
    [ObservableProperty] private string workoutLogWeight = "40";
    [ObservableProperty] private string workoutLogNotes = "";
    [ObservableProperty] private string workoutLogMessage = "";
    // Training Plan properties
[ObservableProperty] private ObservableCollection<TrainingPlanDto> trainingPlans = new();
[ObservableProperty] private TrainingPlanDto? selectedTrainingPlan;
[ObservableProperty] private ObservableCollection<ClientDto> trainingPlanClients = new();
[ObservableProperty] private ObservableCollection<TrainerDto> trainingPlanTrainers = new();
[ObservableProperty] private ClientDto? selectedTrainingPlanClient;
[ObservableProperty] private TrainerDto? selectedTrainingPlanTrainer;
[ObservableProperty] private string planName = "";
[ObservableProperty] private string planStartDate = DateTime.Today.ToString("yyyy-MM-dd");
[ObservableProperty] private string planDurationWeeks = "8";
[ObservableProperty] private string trainingPlanMessage = "";
    // Plan Exercise properties
    [ObservableProperty] private bool isPlanExercisesVisible;
    [ObservableProperty] private ObservableCollection<PlanExerciseDto> planExercises = new();
    [ObservableProperty] private ObservableCollection<ExerciseDto> planExerciseOptions = new();
    [ObservableProperty] private ObservableCollection<TrainingPlanDto> planExerciseTrainingPlans = new();
    [ObservableProperty] private TrainingPlanDto? selectedPlanExerciseTrainingPlan;
    [ObservableProperty] private PlanExerciseDto? selectedPlanExercise;
    [ObservableProperty] private ExerciseDto? selectedPlanExerciseOption;
    [ObservableProperty] private string planExerciseSets = "3";
    [ObservableProperty] private string planExerciseReps = "10";
    [ObservableProperty] private string planExerciseOrder = "1";
    [ObservableProperty] private string planExerciseMessage = "";

    // Navigation
    private void HideAllPages()
    {
        IsDashboardVisible = false;
        IsClientsVisible = false;
        IsTrainersVisible = false;
        IsExercisesVisible = false;
        IsWorkoutLogsVisible = false;
        IsTrainingPlansVisible = false;
        IsPlanExercisesVisible = false;
        IsSettingsVisible = false;
    }

    [RelayCommand]
    private void ShowDashboard()
    {
        HideAllPages();
        CurrentPage = "Dashboard";
        IsDashboardVisible = true;
        _ = LoadDashboardAsync();
    }

    [RelayCommand]
    private async Task ShowClientsAsync()
    {
        HideAllPages();
        CurrentPage = "Clients";
        IsClientsVisible = true;
        await LoadClientsAsync();
    }

    [RelayCommand]
    private async Task ShowTrainersAsync()
    {
        HideAllPages();
        CurrentPage = "Trainers";
        IsTrainersVisible = true;
        await LoadTrainersAsync();
    }

    [RelayCommand]
    private async Task ShowExercisesAsync()
    {
        HideAllPages();
        CurrentPage = "Exercises";
        IsExercisesVisible = true;
        await LoadExercisesAsync();
    }

    [RelayCommand]
    private async Task ShowWorkoutLogsAsync()
    {
        HideAllPages();
        CurrentPage = "Workout Logs";
        IsWorkoutLogsVisible = true;
        await LoadWorkoutLogsAsync();
    }
    [RelayCommand]
private async Task ShowTrainingPlansAsync()
{
    HideAllPages();
    CurrentPage = "Training Plans";
    IsTrainingPlansVisible = true;
    await LoadTrainingPlansAsync();
}
[RelayCommand]
private async Task ShowPlanExercisesAsync()
{
    HideAllPages();
    CurrentPage = "Plan Exercises";
    IsPlanExercisesVisible = true;
    await LoadPlanExercisesAsync();
}
[RelayCommand]
private async Task ShowSettingsAsync()
{
    HideAllPages();
    IsSettingsVisible = true;
    await LoadSettingsAsync();
}
[RelayCommand]
private void AddNewTrainingPlan()
{
    SelectedTrainingPlan = null;
    PlanName = "";
    SelectedTrainingPlanClient = TrainingPlanClients.Count > 0 ? TrainingPlanClients[0] : null;
    SelectedTrainingPlanTrainer = TrainingPlanTrainers.Count > 0 ? TrainingPlanTrainers[0] : null;
    PlanStartDate = DateTime.Today.ToString("yyyy-MM-dd");
    PlanDurationWeeks = "8";
    TrainingPlanMessage = "Enter the new training plan details.";
}

partial void OnSelectedTrainingPlanChanged(TrainingPlanDto? value)
{
    if (value == null) return;

    PlanName = value.PlanName;

    foreach (var client in TrainingPlanClients)
        if (client.ClientId == value.ClientId)
            SelectedTrainingPlanClient = client;

    foreach (var trainer in TrainingPlanTrainers)
        if (trainer.TrainerId == value.TrainerId)
            SelectedTrainingPlanTrainer = trainer;

    PlanStartDate = value.StartDate.ToString("yyyy-MM-dd");
    PlanDurationWeeks = value.DurationWeeks.ToString();
    TrainingPlanMessage = $"Editing training plan #{value.TrainingPlanId}.";
}

[RelayCommand]
private async Task SaveTrainingPlanAsync()
{
    if (string.IsNullOrWhiteSpace(PlanName) ||
        SelectedTrainingPlanClient == null ||
        SelectedTrainingPlanTrainer == null ||
        !DateTime.TryParseExact(PlanStartDate, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) ||
        !int.TryParse(PlanDurationWeeks, out var duration) || duration <= 0)
    {
        TrainingPlanMessage = "Enter a plan name, select a client and trainer, and provide a valid date and duration.";
        return;
    }

    var plan = new TrainingPlanDto
    {
        PlanName = PlanName.Trim(),
        ClientId = SelectedTrainingPlanClient.ClientId,
        TrainerId = SelectedTrainingPlanTrainer.TrainerId,
        StartDate = startDate,
        DurationWeeks = duration
    };

    try
    {
        if (SelectedTrainingPlan == null)
        {
            await _api.CreateTrainingPlanAsync(plan);
            TrainingPlanMessage = "Training plan added successfully.";
        }
        else
        {
            plan.TrainingPlanId = SelectedTrainingPlan.TrainingPlanId;
            await _api.UpdateTrainingPlanAsync(plan);
            TrainingPlanMessage = "Training plan updated successfully.";
        }

        SelectedTrainingPlan = null;
        await LoadTrainingPlansAsync();
    }
    catch (Exception ex)
    {
        TrainingPlanMessage = ex.Message;
    }
}

[RelayCommand]
private async Task DeleteTrainingPlanAsync()
{
    if (SelectedTrainingPlan == null)
    {
        TrainingPlanMessage = "Select a training plan to delete.";
        return;
    }

    try
    {
        await _api.DeleteTrainingPlanAsync(SelectedTrainingPlan.TrainingPlanId);
        SelectedTrainingPlan = null;
        TrainingPlanMessage = "Training plan deleted successfully.";
        await LoadTrainingPlansAsync();
    }
    catch (Exception ex)
    {
        TrainingPlanMessage = ex.Message;
    }
}

    // Dashboard
    [RelayCommand]
    private async Task LoadDashboardAsync()
    {
        try
        {
            var allClients = await _api.GetClientsAsync();
            var allTrainers = await _api.GetTrainersAsync();
            var allExercises = await _api.GetExercisesAsync();

            ClientCount = allClients.Count.ToString();
            TrainerCount = allTrainers.Count.ToString();
            ExerciseCount = allExercises.Count.ToString();
            DatabaseStatus = "Connected to API";
        }
        catch
        {
            DatabaseStatus = "API connection failed";
        }
    }

    // Clients
    [RelayCommand]
    private async Task LoadClientsAsync()
    {
        try
        {
            var result = await _api.GetClientsAsync();
            Clients.Clear();

            foreach (var client in result)
                Clients.Add(client);

            ClientCount = Clients.Count.ToString();
            Message = $"{Clients.Count} clients loaded successfully.";
        }
        catch (Exception ex)
        {
            Message = $"Could not load clients: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddNewClient()
    {
        SelectedClient = null;
        FirstName = "";
        LastName = "";
        Email = "";
        Phone = "";
        Message = "Enter the new client's information.";
    }

    partial void OnSelectedClientChanged(ClientDto? value)
    {
        if (value == null) return;

        FirstName = value.FirstName;
        LastName = value.LastName;
        Email = value.Email;
        Phone = value.Phone ?? "";
        Message = $"Editing client #{value.ClientId}.";
    }

    [RelayCommand]
    private async Task SaveClientAsync()
    {
        var client = new ClientDto
        {
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            Email = Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim()
        };

        try
        {
            if (SelectedClient == null)
            {
                await _api.CreateClientAsync(client);
                Message = "Client added successfully.";
            }
            else
            {
                client.ClientId = SelectedClient.ClientId;
                await _api.UpdateClientAsync(client);
                Message = "Client updated successfully.";
            }

            SelectedClient = null;
            FirstName = LastName = Email = Phone = "";
            await LoadClientsAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteClientAsync()
    {
        if (SelectedClient == null)
        {
            Message = "Select a client to delete.";
            return;
        }

        try
        {
            await _api.DeleteClientAsync(SelectedClient.ClientId);
            SelectedClient = null;
            FirstName = LastName = Email = Phone = "";
            Message = "Client deleted successfully.";
            await LoadClientsAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }
    }

    // Trainers
    [RelayCommand]
    private async Task LoadTrainersAsync()
    {
        try
        {
            var result = await _api.GetTrainersAsync();
            Trainers.Clear();

            foreach (var trainer in result)
                Trainers.Add(trainer);

            TrainerCount = Trainers.Count.ToString();
            TrainerMessage = $"{Trainers.Count} trainers loaded successfully.";
        }
        catch (Exception ex)
        {
            TrainerMessage = $"Could not load trainers: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddNewTrainer()
    {
        SelectedTrainer = null;
        TrainerFirstName = "";
        TrainerLastName = "";
        TrainerEmail = "";
        TrainerSpecialty = "";
        TrainerMessage = "Enter the new trainer's information.";
    }

    partial void OnSelectedTrainerChanged(TrainerDto? value)
    {
        if (value == null) return;

        TrainerFirstName = value.FirstName;
        TrainerLastName = value.LastName;
        TrainerEmail = value.Email;
        TrainerSpecialty = value.Specialty;
        TrainerMessage = $"Editing trainer #{value.TrainerId}.";
    }

    [RelayCommand]
    private async Task SaveTrainerAsync()
    {
        if (string.IsNullOrWhiteSpace(TrainerFirstName) ||
            string.IsNullOrWhiteSpace(TrainerLastName) ||
            string.IsNullOrWhiteSpace(TrainerEmail) ||
            string.IsNullOrWhiteSpace(TrainerSpecialty))
        {
            TrainerMessage = "Please complete all trainer fields.";
            return;
        }

        var trainer = new TrainerDto
        {
            FirstName = TrainerFirstName.Trim(),
            LastName = TrainerLastName.Trim(),
            Email = TrainerEmail.Trim(),
            Specialty = TrainerSpecialty.Trim()
        };

        try
        {
            if (SelectedTrainer == null)
            {
                await _api.CreateTrainerAsync(trainer);
                TrainerMessage = "Trainer added successfully.";
            }
            else
            {
                trainer.TrainerId = SelectedTrainer.TrainerId;
                await _api.UpdateTrainerAsync(trainer);
                TrainerMessage = "Trainer updated successfully.";
            }

            SelectedTrainer = null;
            TrainerFirstName = TrainerLastName = TrainerEmail = TrainerSpecialty = "";
            await LoadTrainersAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            TrainerMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteTrainerAsync()
    {
        if (SelectedTrainer == null)
        {
            TrainerMessage = "Select a trainer to delete.";
            return;
        }

        try
        {
            await _api.DeleteTrainerAsync(SelectedTrainer.TrainerId);
            SelectedTrainer = null;
            TrainerFirstName = TrainerLastName = TrainerEmail = TrainerSpecialty = "";
            TrainerMessage = "Trainer deleted successfully.";
            await LoadTrainersAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            TrainerMessage = ex.Message;
        }
    }

    // Exercises
    [RelayCommand]
    private async Task LoadExercisesAsync()
    {
        try
        {
            var result = await _api.GetExercisesAsync();
            Exercises.Clear();

            foreach (var exercise in result)
                Exercises.Add(exercise);

            ExerciseCount = Exercises.Count.ToString();
            ExerciseMessage = $"{Exercises.Count} exercises loaded successfully.";
        }
        catch (Exception ex)
        {
            ExerciseMessage = $"Could not load exercises: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddNewExercise()
    {
        SelectedExercise = null;
        ExerciseName = "";
        MuscleGroup = "";
        Equipment = "";
        Difficulty = "";
        ExerciseMessage = "Enter the new exercise's information.";
    }

    partial void OnSelectedExerciseChanged(ExerciseDto? value)
    {
        if (value == null) return;

        ExerciseName = value.ExerciseName;
        MuscleGroup = value.MuscleGroup;
        Equipment = value.Equipment;
        Difficulty = value.Difficulty;
        ExerciseMessage = $"Editing exercise #{value.ExerciseId}.";
    }

    [RelayCommand]
    private async Task SaveExerciseAsync()
    {
        if (string.IsNullOrWhiteSpace(ExerciseName) ||
            string.IsNullOrWhiteSpace(MuscleGroup) ||
            string.IsNullOrWhiteSpace(Equipment) ||
            string.IsNullOrWhiteSpace(Difficulty))
        {
            ExerciseMessage = "Please complete all exercise fields.";
            return;
        }

        var exercise = new ExerciseDto
        {
            ExerciseName = ExerciseName.Trim(),
            MuscleGroup = MuscleGroup.Trim(),
            Equipment = Equipment.Trim(),
            Difficulty = Difficulty.Trim()
        };

        try
        {
            if (SelectedExercise == null)
            {
                await _api.CreateExerciseAsync(exercise);
                ExerciseMessage = "Exercise added successfully.";
            }
            else
            {
                exercise.ExerciseId = SelectedExercise.ExerciseId;
                await _api.UpdateExerciseAsync(exercise);
                ExerciseMessage = "Exercise updated successfully.";
            }

            SelectedExercise = null;
            ExerciseName = MuscleGroup = Equipment = Difficulty = "";
            await LoadExercisesAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            ExerciseMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteExerciseAsync()
    {
        if (SelectedExercise == null)
        {
            ExerciseMessage = "Select an exercise to delete.";
            return;
        }

        try
        {
            await _api.DeleteExerciseAsync(SelectedExercise.ExerciseId);
            SelectedExercise = null;
            ExerciseName = MuscleGroup = Equipment = Difficulty = "";
            ExerciseMessage = "Exercise deleted successfully.";
            await LoadExercisesAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            ExerciseMessage = ex.Message;
        }
    }

    // Workout Logs
    [RelayCommand]
    private async Task LoadWorkoutLogsAsync()
    {
        try
        {
            var logs = await _api.GetWorkoutLogsAsync();
            var clients = await _api.GetClientsAsync();
            var exercises = await _api.GetExercisesAsync();
            var statuses = await _api.GetWorkoutStatusesAsync();

            WorkoutLogs.Clear();
            WorkoutLogClients.Clear();
            WorkoutLogExercises.Clear();
            WorkoutStatuses.Clear();

            foreach (var log in logs) WorkoutLogs.Add(log);
            foreach (var client in clients) WorkoutLogClients.Add(client);
            foreach (var exercise in exercises) WorkoutLogExercises.Add(exercise);
            foreach (var status in statuses) WorkoutStatuses.Add(status);

            WorkoutLogMessage = $"{WorkoutLogs.Count} workout logs loaded successfully.";
        }
        catch (Exception ex)
        {
            WorkoutLogMessage = $"Could not load workout logs: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddNewWorkoutLog()
    {
        SelectedWorkoutLog = null;
        SelectedWorkoutLogClient = WorkoutLogClients.Count > 0 ? WorkoutLogClients[0] : null;
        SelectedWorkoutLogExercise = WorkoutLogExercises.Count > 0 ? WorkoutLogExercises[0] : null;
        SelectedWorkoutStatus = WorkoutStatuses.Count > 0 ? WorkoutStatuses[0] : null;

        WorkoutLogDate = DateTime.Today.ToString("yyyy-MM-dd");
        WorkoutLogSets = "3";
        WorkoutLogReps = "10";
        WorkoutLogWeight = "40";
        WorkoutLogNotes = "";
        WorkoutLogMessage = "Enter the workout log details.";
    }

    partial void OnSelectedWorkoutLogChanged(WorkoutLogDto? value)
    {
        if (value == null) return;

        SelectedWorkoutLogClient = null;
        SelectedWorkoutLogExercise = null;
        SelectedWorkoutStatus = null;

        foreach (var client in WorkoutLogClients)
            if (client.ClientId == value.ClientId) SelectedWorkoutLogClient = client;

        foreach (var exercise in WorkoutLogExercises)
            if (exercise.ExerciseId == value.ExerciseId) SelectedWorkoutLogExercise = exercise;

        foreach (var status in WorkoutStatuses)
            if (status.WorkoutStatusId == value.WorkoutStatusId) SelectedWorkoutStatus = status;

        WorkoutLogDate = value.WorkoutDate.ToString("yyyy-MM-dd");
        WorkoutLogSets = value.Sets.ToString();
        WorkoutLogReps = value.Reps.ToString();
        WorkoutLogWeight = value.WeightKg.ToString(CultureInfo.InvariantCulture);
        WorkoutLogNotes = value.Notes ?? "";
        WorkoutLogMessage = $"Editing workout log #{value.WorkoutLogId}.";
    }

    [RelayCommand]
    private async Task SaveWorkoutLogAsync()
    {
        if (SelectedWorkoutLogClient == null ||
            SelectedWorkoutLogExercise == null ||
            SelectedWorkoutStatus == null)
        {
            WorkoutLogMessage = "Select a client, exercise, and status.";
            return;
        }

        if (!DateTime.TryParseExact(WorkoutLogDate, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ||
            !int.TryParse(WorkoutLogSets, out var sets) || sets <= 0 ||
            !int.TryParse(WorkoutLogReps, out var reps) || reps <= 0 ||
            !decimal.TryParse(WorkoutLogWeight, NumberStyles.Number,
                CultureInfo.InvariantCulture, out var weight) || weight < 0)
        {
            WorkoutLogMessage = "Enter a valid date, positive sets/reps, and non-negative weight.";
            return;
        }

        var log = new WorkoutLogDto
        {
            ClientId = SelectedWorkoutLogClient.ClientId,
            ExerciseId = SelectedWorkoutLogExercise.ExerciseId,
            WorkoutStatusId = SelectedWorkoutStatus.WorkoutStatusId,
            WorkoutDate = date,
            Sets = sets,
            Reps = reps,
            WeightKg = weight,
            Notes = string.IsNullOrWhiteSpace(WorkoutLogNotes) ? null : WorkoutLogNotes.Trim()
        };

        try
        {
            if (SelectedWorkoutLog == null)
            {
                await _api.CreateWorkoutLogAsync(log);
                WorkoutLogMessage = "Workout log added successfully.";
            }
            else
            {
                log.WorkoutLogId = SelectedWorkoutLog.WorkoutLogId;
                await _api.UpdateWorkoutLogAsync(log);
                WorkoutLogMessage = "Workout log updated successfully.";
            }

            SelectedWorkoutLog = null;
            await LoadWorkoutLogsAsync();
            await LoadDashboardAsync();
        }
        catch (Exception ex)
        {
            WorkoutLogMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteWorkoutLogAsync()
    {
        if (SelectedWorkoutLog == null)
        {
            WorkoutLogMessage = "Select a workout log to delete.";
            return;
        }

        try
        {
            await _api.DeleteWorkoutLogAsync(SelectedWorkoutLog.WorkoutLogId);
            SelectedWorkoutLog = null;
            WorkoutLogMessage = "Workout log deleted successfully.";
            await LoadWorkoutLogsAsync();
        }
        catch (Exception ex)
        {
            WorkoutLogMessage = ex.Message;
        }
    }
// Training Plans
[RelayCommand]
private async Task LoadTrainingPlansAsync()
{
    try
    {
        var plans = await _api.GetTrainingPlansAsync();
        var clients = await _api.GetClientsAsync();
        var trainers = await _api.GetTrainersAsync();

        TrainingPlans.Clear();
        TrainingPlanClients.Clear();
        TrainingPlanTrainers.Clear();

        foreach (var plan in plans)
            TrainingPlans.Add(plan);

        foreach (var client in clients)
            TrainingPlanClients.Add(client);

        foreach (var trainer in trainers)
            TrainingPlanTrainers.Add(trainer);

        TrainingPlanMessage = $"{TrainingPlans.Count} training plans loaded successfully.";
    }
    catch (Exception ex)
    {
        TrainingPlanMessage = $"Could not load training plans: {ex.Message}";
    }
}
// Plan Exercises
[RelayCommand]
private async Task LoadPlanExercisesAsync()
{
    try
    {
        var plans = await _api.GetTrainingPlansAsync();
        var exercises = await _api.GetExercisesAsync();

        PlanExerciseTrainingPlans.Clear();
        PlanExerciseOptions.Clear();

        foreach (var plan in plans)
            PlanExerciseTrainingPlans.Add(plan);

        foreach (var exercise in exercises)
            PlanExerciseOptions.Add(exercise);

        if (SelectedPlanExerciseTrainingPlan == null ||
            !PlanExerciseTrainingPlans.Any(p =>
                p.TrainingPlanId == SelectedPlanExerciseTrainingPlan.TrainingPlanId))
        {
            SelectedPlanExerciseTrainingPlan =
                PlanExerciseTrainingPlans.Count > 0
                    ? PlanExerciseTrainingPlans[0]
                    : null;
        }

        await RefreshPlanExercisesAsync();

        PlanExerciseMessage =
            $"{PlanExercises.Count} exercises loaded for the selected plan.";
    }
    catch (Exception ex)
    {
        PlanExerciseMessage = $"Could not load plan exercises: {ex.Message}";
    }
}
partial void OnSelectedPlanExerciseTrainingPlanChanged(TrainingPlanDto? value)
{
    SelectedPlanExercise = null;
    _ = RefreshPlanExercisesAsync();
}

[RelayCommand]
private void AddNewPlanExercise()
{
    SelectedPlanExercise = null;

    SelectedPlanExerciseOption =
        PlanExerciseOptions.Count > 0 ? PlanExerciseOptions[0] : null;

    PlanExerciseSets = "3";
    PlanExerciseReps = "10";
    PlanExerciseOrder = (PlanExercises.Count + 1).ToString();

    PlanExerciseMessage = "Enter the exercise details for this plan.";
}

partial void OnSelectedPlanExerciseChanged(PlanExerciseDto? value)
{
    if (value == null)
        return;

    foreach (var exercise in PlanExerciseOptions)
    {
        if (exercise.ExerciseId == value.ExerciseId)
        {
            SelectedPlanExerciseOption = exercise;
            break;
        }
    }

    PlanExerciseSets = value.Sets.ToString();
    PlanExerciseReps = value.Reps.ToString();
    PlanExerciseOrder = value.OrderNumber.ToString();

    PlanExerciseMessage = "Editing the selected plan exercise.";
}
private async Task RefreshPlanExercisesAsync()
{
    PlanExercises.Clear();

    if (SelectedPlanExerciseTrainingPlan == null)
        return;

    var items = await _api.GetPlanExercisesAsync(
        SelectedPlanExerciseTrainingPlan.TrainingPlanId);

    foreach (var item in items)
        PlanExercises.Add(item);
}
[RelayCommand]
private async Task SavePlanExerciseAsync()
{
    if (SelectedPlanExerciseTrainingPlan == null ||
        SelectedPlanExerciseOption == null)
    {
        PlanExerciseMessage = "Select a training plan and an exercise.";
        return;
    }

    if (!int.TryParse(PlanExerciseSets, out var sets) || sets <= 0 ||
        !int.TryParse(PlanExerciseReps, out var reps) || reps <= 0 ||
        !int.TryParse(PlanExerciseOrder, out var order) || order <= 0)
    {
        PlanExerciseMessage = "Sets, reps, and order must be positive numbers.";
        return;
    }

    var item = new PlanExerciseDto
    {
        TrainingPlanId = SelectedPlanExerciseTrainingPlan.TrainingPlanId,
        ExerciseId = SelectedPlanExerciseOption.ExerciseId,
        Sets = sets,
        Reps = reps,
        OrderNumber = order
    };

    try
    {
        if (SelectedPlanExercise == null)
        {
            await _api.CreatePlanExerciseAsync(item);
            PlanExerciseMessage = "Exercise added to the plan.";
        }
        else
        {
            await _api.UpdatePlanExerciseAsync(item);
            PlanExerciseMessage = "Plan exercise updated.";
        }

        SelectedPlanExercise = null;
        await RefreshPlanExercisesAsync();
    }
    catch (Exception ex)
    {
        PlanExerciseMessage = ex.Message;
    }
}

[RelayCommand]
private async Task DeletePlanExerciseAsync()
{
    if (SelectedPlanExerciseTrainingPlan == null ||
        SelectedPlanExercise == null)
    {
        PlanExerciseMessage = "Select a plan exercise to delete.";
        return;
    }

    try
    {
        await _api.DeletePlanExerciseAsync(
            SelectedPlanExercise.TrainingPlanId,
            SelectedPlanExercise.ExerciseId);

        SelectedPlanExercise = null;
        PlanExerciseMessage = "Exercise removed from the plan.";
        await RefreshPlanExercisesAsync();
    }
    catch (Exception ex)
    {
        PlanExerciseMessage = ex.Message;
    }
}

private async Task LoadSettingsAsync()
{
    try
    {
        Settings.Clear();

        var items = await _api.GetSettingsAsync();

        foreach (var item in items)
        {
            Settings.Add(item);
        }

        SettingsMessage = $"{Settings.Count} settings loaded.";
    }
    catch (Exception ex)
    {
        SettingsMessage = $"Could not load settings: {ex.Message}";
    }
}
}
