
using CalorieBurn.Application.DTOs.Prediction;
using CalorieBurn.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalorieBurnPrediction.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PredictionController : ControllerBase
{
    private readonly ICaloriePredictionService _predictionService;

    public PredictionController(
        ICaloriePredictionService predictionService)
    {
        _predictionService = predictionService;
    }

    [HttpPost]
    public async Task<ActionResult<PredictionResponseDto>> Predict(
        [FromBody] PredictionRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _predictionService.PredictAsync(
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { message = "AI prediction service is currently unavailable." });
        }
    }
}
