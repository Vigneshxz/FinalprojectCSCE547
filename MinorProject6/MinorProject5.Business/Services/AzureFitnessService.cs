
using System.Net.Http;

namespace MinorProject5.Business.Services;

public class AzureFitnessService
{
    private readonly HttpClient _httpClient;

    public AzureFitnessService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> CalculateBMIAsync(
        double weightKg, double heightM)
    {
        string url =
            $"api/CalculateBMI?weightKg={weightKg.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            $"&heightM={heightM.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        using var response = await _httpClient.GetAsync(url);

        string result = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        return result;
    }

    public async Task<string> CalculateWorkoutVolumeAsync(
        int sets, int reps, double weightKg)
    {
        string url =
            $"api/CalculateWorkoutVolume?sets={sets}&reps={reps}" +
            $"&weightKg={weightKg.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        using var response = await _httpClient.GetAsync(url);

        string result = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        return result;
    }
}
