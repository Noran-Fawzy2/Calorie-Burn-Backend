
using System.Net.Http.Json;
using CalorieBurn.Application.DTOs.Prediction;
using CalorieBurn.Application.Interfaces;

namespace CalorieBurn.Infrastructure.Services;

public class CaloriePredictionService : ICaloriePredictionService
{
    private readonly HttpClient _httpClient;

    public CaloriePredictionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PredictionResponseDto> PredictAsync(
        PredictionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "predict",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PredictionResponseDto>(
            cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "AI service returned an empty prediction response.");
    }
}
