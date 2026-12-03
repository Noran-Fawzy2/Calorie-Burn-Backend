
using System.Text.Json.Serialization;

namespace CalorieBurn.Application.DTOs.Prediction;

public class PredictionResponseDto
{
    [JsonPropertyName("predicted_calories")]
    public double PredictedCalories { get; set; }
}
