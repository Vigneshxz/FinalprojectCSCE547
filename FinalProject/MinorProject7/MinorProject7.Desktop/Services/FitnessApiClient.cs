
using System.Net;
using System.Net.Http.Json;
using MinorProject7.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace MinorProject7.Desktop.Services;

public class FitnessApiClient
{
    private readonly HttpClient _http;

    public FitnessApiClient(HttpClient http)
    {
        _http = http;
    }

    private async Task<List<T>> GetAllAsync<T>(string endpoint)
    {
        return await _http.GetFromJsonAsync<List<T>>(endpoint)
               ?? new List<T>();
    }

    private async Task<T?> GetByIdAsync<T>(string endpoint)
    {
        using var response = await _http.GetAsync(endpoint);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return default;

        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>();
    }

    private async Task CreateAsync<T>(string endpoint, T item)
    {
        using var response = await _http.PostAsJsonAsync(endpoint, item);
        await EnsureSuccessAsync(response);
    }

    private async Task UpdateAsync<T>(string endpoint, T item)
    {
        using var response = await _http.PostAsJsonAsync(endpoint, item);
        await EnsureSuccessAsync(response);
    }
    private async Task UpdatePutAsync<T>(string endpoint, T item)
    {
        using var response = await _http.PutAsJsonAsync(endpoint, item);
        await EnsureSuccessAsync(response);
    }

    private async Task DeleteAsync(string endpoint)
    {
        using var response = await _http.DeleteAsync(endpoint);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        string message = await response.Content.ReadAsStringAsync();

        throw new InvalidOperationException(
            string.IsNullOrWhiteSpace(message)
                ? $"API request failed: {(int)response.StatusCode} {response.ReasonPhrase}"
                : message);
    }

    // CLIENTS
    public Task<List<ClientDto>> GetClientsAsync()
        => GetAllAsync<ClientDto>("api/clients");

    public Task<ClientDto?> GetClientAsync(int id)
        => GetByIdAsync<ClientDto>($"api/clients/{id}");

    public Task CreateClientAsync(ClientDto client)
        => CreateAsync("api/clients", client);

    public Task UpdateClientAsync(ClientDto client)
        => UpdateAsync($"api/clients/{client.ClientId}", client);

    public Task DeleteClientAsync(int id)
        => DeleteAsync($"api/clients/{id}");

    // TRAINERS
    public Task<List<TrainerDto>> GetTrainersAsync()
        => GetAllAsync<TrainerDto>("api/trainers");

    public Task<TrainerDto?> GetTrainerAsync(int id)
        => GetByIdAsync<TrainerDto>($"api/trainers/{id}");

    public Task CreateTrainerAsync(TrainerDto trainer)
        => CreateAsync("api/trainers", trainer);

    public Task UpdateTrainerAsync(TrainerDto trainer)
        => UpdateAsync($"api/trainers/{trainer.TrainerId}", trainer);

    public Task DeleteTrainerAsync(int id)
        => DeleteAsync($"api/trainers/{id}");

    // EXERCISES
    public Task<List<ExerciseDto>> GetExercisesAsync()
        => GetAllAsync<ExerciseDto>("api/exercises");

    public Task<ExerciseDto?> GetExerciseAsync(int id)
        => GetByIdAsync<ExerciseDto>($"api/exercises/{id}");

    public Task CreateExerciseAsync(ExerciseDto exercise)
        => CreateAsync("api/exercises", exercise);

    public Task UpdateExerciseAsync(ExerciseDto exercise)
        => UpdateAsync($"api/exercises/{exercise.ExerciseId}", exercise);

    public Task DeleteExerciseAsync(int id)
        => DeleteAsync($"api/exercises/{id}");


// WORKOUT LOGS
public Task<List<WorkoutLogDto>> GetWorkoutLogsAsync()
    => GetAllAsync<WorkoutLogDto>("api/WorkoutLogs");

public Task<WorkoutLogDto?> GetWorkoutLogAsync(int id)
    => GetByIdAsync<WorkoutLogDto>($"api/WorkoutLogs/{id}");

public Task CreateWorkoutLogAsync(WorkoutLogDto log)
    => CreateAsync("api/WorkoutLogs", log);

public Task UpdateWorkoutLogAsync(WorkoutLogDto log)
    => UpdatePutAsync($"api/WorkoutLogs/{log.WorkoutLogId}", log);

public Task DeleteWorkoutLogAsync(int id)
    => DeleteAsync($"api/WorkoutLogs/{id}");

// WORKOUT STATUSES
public Task<List<WorkoutStatusDto>> GetWorkoutStatusesAsync()
    => GetAllAsync<WorkoutStatusDto>("api/WorkoutStatuses");

    // TRAINING PLANS

    public Task<List<TrainingPlanDto>> GetTrainingPlansAsync()
        => GetAllAsync<TrainingPlanDto>("api/TrainingPlans");

    public Task<TrainingPlanDto?> GetTrainingPlanAsync(int id)
        => GetByIdAsync<TrainingPlanDto>($"api/TrainingPlans/{id}");

    public Task CreateTrainingPlanAsync(TrainingPlanDto plan)
        => CreateAsync("api/TrainingPlans", plan);

    public Task UpdateTrainingPlanAsync(TrainingPlanDto plan)
        => UpdateAsync($"api/TrainingPlans/{plan.TrainingPlanId}", plan);

    public Task DeleteTrainingPlanAsync(int id)
        => DeleteAsync($"api/TrainingPlans/{id}");

    // PLAN EXERCISES
    public Task<List<PlanExerciseDto>> GetPlanExercisesAsync(int planId)
        => GetAllAsync<PlanExerciseDto>($"api/PlanExercises/{planId}");

    public Task CreatePlanExerciseAsync(PlanExerciseDto item)
        => CreateAsync("api/PlanExercises", item);

    public Task UpdatePlanExerciseAsync(PlanExerciseDto item)
        => UpdateAsync("api/PlanExercises/update", item);

    public Task DeletePlanExerciseAsync(int trainingPlanId, int exerciseId)
        => DeleteAsync($"api/PlanExercises/{trainingPlanId}/{exerciseId}");

// SETTINGS
public Task<List<SettingDto>> GetSettingsAsync()
    => GetAllAsync<SettingDto>("api/Settings");

public Task<SettingDto?> GetSettingAsync(int id)
    => GetByIdAsync<SettingDto>($"api/Settings/{id}");
}
