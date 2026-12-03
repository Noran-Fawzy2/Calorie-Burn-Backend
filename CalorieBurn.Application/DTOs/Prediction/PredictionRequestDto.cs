
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CalorieBurn.Application.DTOs.Prediction;

public class PredictionRequestDto
{
    [JsonPropertyName("age")]
    [Range(1, 120)]
    public int Age { get; set; }

    [JsonPropertyName("gender")]
    [Required]
    [RegularExpression("^(male|female)$")]
    public string Gender { get; set; } = string.Empty;

    [JsonPropertyName("weight")]
    [Range(1, 500)]
    public double Weight { get; set; }

    [JsonPropertyName("height")]
    [Range(1, 300)]
    public double Height { get; set; }

    [JsonPropertyName("duration")]
    [Range(1, 600)]
    public double Duration { get; set; }

    [JsonPropertyName("heart_rate")]
    [Range(1, 250)]
    public double HeartRate { get; set; }

    [JsonPropertyName("body_temp")]
    [Range(25, 45)]
    public double BodyTemp { get; set; }
}
