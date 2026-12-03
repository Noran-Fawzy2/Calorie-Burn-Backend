
using CalorieBurn.Application.DTOs.Prediction;

namespace CalorieBurn.Application.Interfaces;

public interface ICaloriePredictionService
{
    Task<PredictionResponseDto> PredictAsync(
        PredictionRequestDto request,
        CancellationToken cancellationToken = default);
}
